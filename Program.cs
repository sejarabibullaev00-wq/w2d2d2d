using CollegeApi.Data;
using CollegeApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CollegeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CollegeDB")));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

// STUDENTS
app.MapGet("/students/all", async (CollegeDbContext db) =>
    Results.Ok(await db.Students.AsNoTracking().OrderBy(x => x.Id).ToListAsync()));

app.MapGet("/students/{id:int}", async (int id, CollegeDbContext db) =>
{
    var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    return student is null ? Results.NotFound(new { message = "Студент не найден." }) : Results.Ok(student);
});

app.MapPost("/students/add", async (StudentCreate model, CollegeDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(model.FirstName) || string.IsNullOrWhiteSpace(model.LastName))
        return Results.BadRequest(new { message = "Имя и фамилия обязательны." });

    if (model.GroupId.HasValue && !await db.Groups.AnyAsync(x => x.Id == model.GroupId.Value))
        return Results.BadRequest(new { message = "Указанная группа не найдена." });

    var student = new Student
    {
        FirstName = model.FirstName.Trim(),
        LastName = model.LastName.Trim(),
        GroupId = model.GroupId
    };

    db.Students.Add(student);
    await db.SaveChangesAsync();
    return Results.Created($"/students/{student.Id}", student);
});

app.MapPut("/students/{id:int}", async (int id, StudentCreate model, CollegeDbContext db) =>
{
    var student = await db.Students.FindAsync(id);
    if (student is null)
        return Results.NotFound(new { message = "Студент не найден." });

    if (string.IsNullOrWhiteSpace(model.FirstName) || string.IsNullOrWhiteSpace(model.LastName))
        return Results.BadRequest(new { message = "Имя и фамилия обязательны." });

    if (model.GroupId.HasValue && !await db.Groups.AnyAsync(x => x.Id == model.GroupId.Value))
        return Results.BadRequest(new { message = "Указанная группа не найдена." });

    student.FirstName = model.FirstName.Trim();
    student.LastName = model.LastName.Trim();
    student.GroupId = model.GroupId;

    await db.SaveChangesAsync();
    return Results.Ok(student);
});

app.MapDelete("/students/{id:int}", async (int id, CollegeDbContext db) =>
{
    var student = await db.Students.FindAsync(id);
    if (student is null)
        return Results.NotFound(new { message = "Студент не найден." });

    db.Students.Remove(student);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// GROUPS
app.MapGet("/groups/all", async (CollegeDbContext db) =>
    Results.Ok(await db.Groups.AsNoTracking().OrderBy(x => x.Id).ToListAsync()));

app.MapPost("/groups/add", async (GroupCreate model, CollegeDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(model.Name))
        return Results.BadRequest(new { message = "Название группы обязательно." });

    var group = new Group { Name = model.Name.Trim() };
    db.Groups.Add(group);
    await db.SaveChangesAsync();
    return Results.Created($"/groups/{group.Id}", group);
});

app.MapPut("/groups/{id:int}", async (int id, GroupCreate model, CollegeDbContext db) =>
{
    var group = await db.Groups.FindAsync(id);
    if (group is null)
        return Results.NotFound(new { message = "Группа не найдена." });

    if (string.IsNullOrWhiteSpace(model.Name))
        return Results.BadRequest(new { message = "Название группы обязательно." });

    group.Name = model.Name.Trim();
    await db.SaveChangesAsync();
    return Results.Ok(group);
});

app.MapDelete("/groups/{id:int}", async (int id, CollegeDbContext db) =>
{
    var group = await db.Groups.FindAsync(id);
    if (group is null)
        return Results.NotFound(new { message = "Группа не найдена." });

    if (await db.Students.AnyAsync(student => student.GroupId == id))
        return Results.Conflict(new { message = "Нельзя удалить группу, в которой есть студенты." });

    db.Groups.Remove(group);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// SUBJECTS
app.MapGet("/subjects/all", async (CollegeDbContext db) =>
    Results.Ok(await db.Subjects.AsNoTracking().OrderBy(x => x.Id).ToListAsync()));

app.MapPost("/subjects/add", async (SubjectCreate model, CollegeDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(model.Name))
        return Results.BadRequest(new { message = "Название предмета обязательно." });

    var subject = new Subject { Name = model.Name.Trim() };
    db.Subjects.Add(subject);
    await db.SaveChangesAsync();
    return Results.Created($"/subjects/{subject.Id}", subject);
});

app.MapPut("/subjects/{id:int}", async (int id, SubjectCreate model, CollegeDbContext db) =>
{
    var subject = await db.Subjects.FindAsync(id);
    if (subject is null)
        return Results.NotFound(new { message = "Предмет не найден." });

    if (string.IsNullOrWhiteSpace(model.Name))
        return Results.BadRequest(new { message = "Название предмета обязательно." });

    subject.Name = model.Name.Trim();
    await db.SaveChangesAsync();
    return Results.Ok(subject);
});

app.MapDelete("/subjects/{id:int}", async (int id, CollegeDbContext db) =>
{
    var subject = await db.Subjects.FindAsync(id);
    if (subject is null)
        return Results.NotFound(new { message = "Предмет не найден." });

    if (await db.Grades.AnyAsync(grade => grade.SubjectId == id))
        return Results.Conflict(new { message = "Нельзя удалить предмет, по которому уже выставлены оценки." });

    db.Subjects.Remove(subject);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// TEACHERS
app.MapGet("/teachers/all", async (CollegeDbContext db) =>
    Results.Ok(await db.Teachers.AsNoTracking().OrderBy(x => x.Id).ToListAsync()));

app.MapPost("/teachers/add", async (TeacherCreate model, CollegeDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(model.FirstName) || string.IsNullOrWhiteSpace(model.LastName))
        return Results.BadRequest(new { message = "Имя и фамилия преподавателя обязательны." });

    var teacher = new Teacher
    {
        FirstName = model.FirstName.Trim(),
        LastName = model.LastName.Trim()
    };
    db.Teachers.Add(teacher);
    await db.SaveChangesAsync();
    return Results.Created($"/teachers/{teacher.Id}", teacher);
});

app.MapPut("/teachers/{id:int}", async (int id, TeacherCreate model, CollegeDbContext db) =>
{
    var teacher = await db.Teachers.FindAsync(id);
    if (teacher is null)
        return Results.NotFound(new { message = "Преподаватель не найден." });

    if (string.IsNullOrWhiteSpace(model.FirstName) || string.IsNullOrWhiteSpace(model.LastName))
        return Results.BadRequest(new { message = "Имя и фамилия преподавателя обязательны." });

    teacher.FirstName = model.FirstName.Trim();
    teacher.LastName = model.LastName.Trim();
    await db.SaveChangesAsync();
    return Results.Ok(teacher);
});

app.MapDelete("/teachers/{id:int}", async (int id, CollegeDbContext db) =>
{
    var teacher = await db.Teachers.FindAsync(id);
    if (teacher is null)
        return Results.NotFound(new { message = "Преподаватель не найден." });

    db.Teachers.Remove(teacher);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// GRADES
app.MapGet("/grades/all", async (CollegeDbContext db) =>
    Results.Ok(await db.Grades.AsNoTracking().OrderBy(x => x.Id).ToListAsync()));

app.MapPost("/grades/add", async (GradeCreate model, CollegeDbContext db) =>
{
    if (model.Value < 1 || model.Value > 5)
        return Results.BadRequest(new { message = "Оценка должна быть от 1 до 5." });

    if (!await db.Students.AnyAsync(x => x.Id == model.StudentId))
        return Results.BadRequest(new { message = "Студент не найден." });

    if (!await db.Subjects.AnyAsync(x => x.Id == model.SubjectId))
        return Results.BadRequest(new { message = "Предмет не найден." });

    var grade = new Grade
    {
        StudentId = model.StudentId,
        SubjectId = model.SubjectId,
        Value = model.Value
    };
    db.Grades.Add(grade);
    await db.SaveChangesAsync();
    return Results.Created($"/grades/{grade.Id}", grade);
});

app.MapPut("/grades/{id:int}", async (int id, GradeCreate model, CollegeDbContext db) =>
{
    var grade = await db.Grades.FindAsync(id);
    if (grade is null)
        return Results.NotFound(new { message = "Оценка не найдена." });

    if (model.Value < 1 || model.Value > 5)
        return Results.BadRequest(new { message = "Оценка должна быть от 1 до 5." });

    if (!await db.Students.AnyAsync(x => x.Id == model.StudentId))
        return Results.BadRequest(new { message = "Студент не найден." });

    if (!await db.Subjects.AnyAsync(x => x.Id == model.SubjectId))
        return Results.BadRequest(new { message = "Предмет не найден." });

    grade.StudentId = model.StudentId;
    grade.SubjectId = model.SubjectId;
    grade.Value = model.Value;
    await db.SaveChangesAsync();
    return Results.Ok(grade);
});

app.MapDelete("/grades/{id:int}", async (int id, CollegeDbContext db) =>
{
    var grade = await db.Grades.FindAsync(id);
    if (grade is null)
        return Results.NotFound(new { message = "Оценка не найдена." });

    db.Grades.Remove(grade);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapFallbackToFile("index.html");
app.Run();

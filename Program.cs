var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Library Management System API");

// =======================
// Books
// =======================
app.MapGet("/api/books", () =>
{
    return Results.Ok("List of all books");
});

app.MapGet("/api/books/{id}", (int id) =>
{
    return Results.Ok($"Details of book with ID {id}");
});

app.MapPost("/api/books", () =>
{
    return Results.Created("/api/books/1", "Book added successfully");
});

app.MapPut("/api/books/{id}", (int id) =>
{
    return Results.Ok($"Book with ID {id} updated");
});

app.MapDelete("/api/books/{id}", (int id) =>
{
    return Results.Ok($"Book with ID {id} deleted");
});

// =======================
// Readers
// =======================
app.MapGet("/api/readers", () =>
{
    return Results.Ok("List of all readers");
});

app.MapGet("/api/readers/{id}", (int id) =>
{
    return Results.Ok($"Details of reader with ID {id}");
});

app.MapPost("/api/readers", () =>
{
    return Results.Created("/api/readers/1", "Reader added successfully");
});

app.MapPut("/api/readers/{id}", (int id) =>
{
    return Results.Ok($"Reader with ID {id} updated");
});

app.MapDelete("/api/readers/{id}", (int id) =>
{
    return Results.Ok($"Reader with ID {id} deleted");
});

// =======================
// Borrowings
// =======================
app.MapGet("/api/borrowings", () =>
{
    return Results.Ok("List of all borrowings");
});

app.MapGet("/api/borrowings/{id}", (int id) =>
{
    return Results.Ok($"Details of borrowing with ID {id}");
});

app.MapPost("/api/borrowings", () =>
{
    return Results.Ok("Borrowing created successfully");
});

app.MapPut("/api/borrowings/{id}", (int id) =>
{
    return Results.Ok($"Borrowing with ID {id} updated");
});

app.MapDelete("/api/borrowings/{id}", (int id) =>
{
    return Results.Ok($"Borrowing with ID {id} canceled");
});

// =======================
// Overdue Calculation
// =======================
app.MapGet("/api/borrowings/{id}/overdue", (int id) =>
{
    DateTime borrowDate = DateTime.Now.AddDays(-20); // fake borrowed date
    int allowedDays = 14;
    int overdueDays = (DateTime.Now - borrowDate).Days - allowedDays;
    overdueDays = overdueDays < 0 ? 0 : overdueDays;

    decimal charge = overdueDays * 1.0m;

    return Results.Ok(new
    {
        BorrowingId = id,
        OverdueDays = overdueDays,
        Charge = $"${charge}"
    });
});

app.Run();

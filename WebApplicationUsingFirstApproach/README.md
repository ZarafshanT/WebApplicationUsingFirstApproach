# TodoList API - Beginner's Guide

This guide explains how to run your TodoList project and understand how the code works.

## 1. How to Run the Project

1.  **Open Terminal**: Open your command prompt or terminal.
2.  **Navigate to Project**: Go to the project folder:
    ```bash
    cd d:\DotNetProjects\WebApplicationUsingFirstApproach\WebApplicationUsingFirstApproach
    ```
3.  **Run**: Type the following command and press Enter:
    ```bash
    dotnet run
    ```
4.  **Check Output**: You will see output like `Now listening on: http://localhost:5000`. This means your server is running.

    *   **Swagger UI**: Open your browser and go to `http://localhost:5xxx/swagger` (replace 5xxx with the port shown in terminal). This is where you can verify and test your APIs.

Alternatively, you can use a tool like **Postman** or **curl**:

*   **GET (List all)**: `GET http://localhost:5000/api/todoitems`
*   **POST (Create)**:
    *   URL: `http://localhost:5000/api/todoitems`
    *   Body (JSON): `{"name":"Walk dog", "isComplete":false}`

## 3. Code Explanation (Step-by-Step)

Here is a breakdown of the files we created:

### 1. `Models/TodoItem.cs` (The Structure)
This file defines **what a "Todo Item" looks like**. It's just a class with properties.
*   `Id`: A unique number to identify the item.
*   `Name`: The description of the task (e.g., "Buy milk").
*   `IsComplete`: A simple true/false to say if it's done.

### 2. `Data/TodoListContext.cs` (The Database Bridge)
This file tells the application **how to talk to the database**.
*   It inherits from `DbContext` (a helper from Microsoft).
*   `DbSet<TodoItem> TodoItems`: This represents your "Table" of items in the database.

### 3. `Controllers/TodoItemsController.cs` (The Logic)
This is the **brain** of your API. It receives requests from the user (browser/app) and decides what to do.
*   `[HttpGet]`: When you ask for data, this runs. It fetches the list from `_context.TodoItems`.
*   `[HttpPost]`: When you send data, this runs. It adds your new item to the database and saves it.
*   `[HttpPut]`: Updates an item.
*   `[HttpDelete]`: Deletes an item.

### 4. `Program.cs` (The Setup)
This is the **starting point** of your application.
*   `builder.Services.AddControllers()`: Tells the app "We use controllers".
*   `builder.Services.AddDbContext...`: Connects the "In-Memory" database (a temporary database that lives in RAM).
*   `app.MapControllers()`: Tells the app to look at your Controllers to find the API routes.

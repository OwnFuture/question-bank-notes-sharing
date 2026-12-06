Migrations go here. After adding your entities and configurations, from the `backend` folder:

    dotnet tool restore
    dotnet ef migrations add InitialCreate --project src/QuestionBank.Api --output-dir Infrastructure/Persistence/Migrations

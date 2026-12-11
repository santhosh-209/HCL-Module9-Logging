Module 9: Logging

Use Case: Audit & Error Logging for Student API

Question: In a production Web API, developers cannot watch Console.WriteLine() outputs—they need persistent, structured logs saved to files to track user activity and debug errors. Configure Serilog in an ASP.NET Core Web API to log student lookups, warnings for missing records, and unexpected exceptions. Setup Packages (NuGet): • Serilog.AspNetCore • Serilog.Sinks.Console • Serilog.Sinks.File

Requirements:

Configure Serilog (Program.cs): Set up Serilog to write logs to both the Console and a daily rolling file (logs/student-api-.txt).
Structured Logging (ILogger): Inject ILogger into the controller and log: LogInformation: When a student is successfully retrieved (using structured placeholders like {StudentId} instead of string interpolation $""). LogWarning: When someone searches for a StudentId that does not exist (404 Not Found). LogError: Catch and log an unexpected error (e.g., simulating a crash or invalid operation) with the exception details.

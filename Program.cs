using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Task_1.Data;
using Task_1.Models;

using var db = new AppDbContext();
db.Database.EnsureCreated();

SeedData.Seed(db);

Console.WriteLine("Comparing EF LINQ vs SQL Recursive CTE...");
Console.WriteLine("------------------------------------------");

// ==============================
// 1. EF + LINQ
// ==============================
var swEf = Stopwatch.StartNew();

var allCategoriesEf = db.Categories.AsNoTracking().ToList();
var treeEf = TreeBuilder.BuildTree(allCategoriesEf);

swEf.Stop();

Console.WriteLine("\nEF + LINQ Tree:");
TreeBuilder.PrintTree(treeEf);

Console.WriteLine($"\nEF + LINQ Time = {swEf.ElapsedMilliseconds} ms");


// ==============================
// 2. SQL (Recursive CTE)
// ==============================
var swSql = Stopwatch.StartNew();

var sqlResult = db.Categories
    .FromSqlRaw(@"
                WITH RECURSIVE cte AS (
                    SELECT Id, Name, ParentId
                    FROM Categories
                    WHERE ParentId IS NULL
                    UNION ALL
                    SELECT c.Id, c.Name, c.ParentId
                    FROM Categories c
                    JOIN cte ON c.ParentId = cte.Id
                )
                SELECT * FROM cte;
            ")
    .AsNoTracking()
    .ToList();

var treeSql = TreeBuilder.BuildTree(sqlResult);

swSql.Stop();

Console.WriteLine("\nSQL Recursive CTE Tree:");
TreeBuilder.PrintTree(treeSql);

Console.WriteLine($"\nSQL CTE Time = {swSql.ElapsedMilliseconds} ms");


// ==============================
// FINAL COMPARISON
// ==============================
Console.WriteLine("\n======================================");
Console.WriteLine("Performance Comparison");
Console.WriteLine("======================================");
Console.WriteLine($"EF LINQ Time  : {swEf.ElapsedMilliseconds} ms");
Console.WriteLine($"SQL CTE Time  : {swSql.ElapsedMilliseconds} ms");

Console.WriteLine("\nWinner = " + (swEf.ElapsedMilliseconds > swSql.ElapsedMilliseconds ? "SQL CTE" : "EF LINQ"));
Console.WriteLine("======================================");


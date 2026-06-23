Ques 1:   What is an ORM? Explain in simple terms what EF Core does and why it saves you time compared to raw SQL.
Ans:      An ORM (Object Relational Mapper) is a tool that allows developers to work with database data using C# objects instead of writing SQL queries. EF Core saves time because it automatically handles database operations such as creating, reading, updating, and deleting records.

Ques 2:  What is the difference between DbContext and DbSet? What is the role of each?
Ans:     DbContext is the main class that manages the connection to the database and tracks changes made to data. DbSet represents a table in the database and is used to query and manipulate records in that table.

Ques 3:  What does a migration do? Why do you run two separate commands (migration add and database update)?
Ans:     A migration records changes made to the data model so that the database can be updated accordingly. Add-Migration creates the migration files, while Update-Database applies those changes to the actual database.

Ques 4:  What happens if you forget to call SaveChanges() after adding or changing a record?
Ans:     The changes will only exist in memory and will not be saved to the database. As a result, no new records will be added and no updates will be stored.

Ques 5:  What does REST mean? Name the four HTTP methods used in REST and state what each one is for.
Ans:     REST stands for Representational State Transfer and is a style for building web APIs. GET is used to retrieve data, POST is used to create data, PUT is used to update data, and DELETE is used to remove data.

Ques 6: When should your API return 201 Created instead of 200 OK? When should it return 204 No Content?
Ans:    An API should return 201 Created when a new resource has been successfully created, such as after a POST request. It should return 204 No Content when an update or delete operation succeeds but there is no data that needs to be returned to the client.
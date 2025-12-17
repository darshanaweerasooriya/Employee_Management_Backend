var builder = WebApplication.CreateBuilder(args);

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:3000") // React app URL
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

// Add services
builder.Services.AddSingleton<employee_Management.Data.DbConnection>();
builder.Services.AddTransient<employee_Management.Services.EmployeeService>();
builder.Services.AddTransient<employee_Management.Services.DepartmentService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable CORS
app.UseCors("AllowReactApp"); // <<< this line is important

// Swagger in dev
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

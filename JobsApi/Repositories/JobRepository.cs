using MySql.Data.MySqlClient;
using JobsApi.Data;
using JobsApi.Models;

namespace JobsApi.Repositories;

public class JobRepository
{
    private readonly Database _database;

    public JobRepository(Database database)
    {
        _database = database;
    }

    // Método GET que ya tienes funcionando
    public List<Job> GetAllJobs()
    {
        var jobs = new List<Job>();
        using var connection = _database.GetConnection();
        connection.Open();

        var query = "SELECT * FROM jobs";
        using var command = new MySqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            jobs.Add(new Job
            {
                Id = reader.GetInt32("id"),
                Title = reader.GetString("title"),
                Type = reader.GetString("type"),
                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description"),
                Location = reader.GetString("location"),
                Salary = reader.GetString("salary"),
                Company = new Company
                {
                    Name = reader.GetString("company_name"),
                    Description = reader.IsDBNull(reader.GetOrdinal("company_description")) ? null : reader.GetString("company_description"),
                    ContactEmail = reader.GetString("contact_email")
                },
                ContactPhone = reader.IsDBNull(reader.GetOrdinal("contact_phone")) ? null : reader.GetString("contact_phone")
            });
        }

        return jobs;
    }

    // Nuevo método POST para insertar empleos
    public void AddJob(Job job)
    {
        using var connection = _database.GetConnection();
        connection.Open();

        var query = @"INSERT INTO jobs (title, type, description, location, salary, company_name, company_description, contact_email, contact_phone) 
                      VALUES (@title, @type, @description, @location, @salary, @company_name, @company_description, @contact_email, @contact_phone)";

        using var command = new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@title", job.Title);
        command.Parameters.AddWithValue("@type", job.Type);
        command.Parameters.AddWithValue("@description", (object?)job.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@location", job.Location);
        command.Parameters.AddWithValue("@salary", job.Salary);
        command.Parameters.AddWithValue("@company_name", job.Company.Name);
        command.Parameters.AddWithValue("@company_description", (object?)job.Company.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@contact_email", job.Company.ContactEmail);
        command.Parameters.AddWithValue("@contact_phone", (object?)job.ContactPhone ?? DBNull.Value);

        command.ExecuteNonQuery();
    }
}
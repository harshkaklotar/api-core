using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Server;

namespace asp.net_core_API.Controllers
{
	[Route("/[controller]")]
	[ApiController]
	public class UserController : ControllerBase
	{
		const string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=asp.net-core-API;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

		[HttpGet(Name = "GetUser")]
		public IActionResult Get()
		{
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			sqlConnection.Open();

			string selectQuery = "select * from Users";
			SqlCommand command = new SqlCommand(selectQuery, sqlConnection);

			SqlDataReader reader = command.ExecuteReader();

			List<Users> list = new List<Users>();
			while (reader.Read())
			{
				Users u = new Users();
				u.Id = reader.GetInt32(0);
				u.name = reader.GetString(1);
				u.email = reader.GetString(2);
				u.password = reader.GetString(3);
				list.Add(u);
			}

			sqlConnection.Close();


			return Ok(new
			{
				status = "success",
				data = list
			});
		}

		[HttpPost(Name = "addUser")]
		public IActionResult Post([FromBody] Users users)
		{
			SqlConnection connection = new SqlConnection(connectionString);
			connection.Open();

			string Query = "insert into users (name , email , password) values (@Name , @Email , @Password)";
			SqlCommand command = new SqlCommand(Query, connection);
			command.Parameters.AddWithValue("@Name", users.name);
			command.Parameters.AddWithValue("@Email", users.email);
			command.Parameters.AddWithValue("@Password", users.password);
			command.ExecuteNonQuery();

			connection.Close();

			return Ok(new
			{
				status = "success",
				messeage = "user add succesful"
			});
		}

		[HttpDelete("{id}" ,Name = "deleteUser")]
		public IActionResult Delete(int id)
		{
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			sqlConnection.Open();

			string Query = "delete from users where id = @ID";
			SqlCommand command = new SqlCommand(Query , sqlConnection);
			command.Parameters.AddWithValue("@ID", id);
			int dic = command.ExecuteNonQuery();
			sqlConnection.Close();
			

			if(dic > 0)
			{
				return Ok(new
				{
					status = "success",
					message = "user delete successfuly"
				});
			}
			else
			{
				return NotFound(new
				{
					status = "error",
					messeage = "user not found"
				});
			}
		}

		[HttpPatch("{id}" , Name = "updateUser")]

		public IActionResult Updata (int id , [FromBody] Users users)
		{
			SqlConnection sqlConnection = new SqlConnection(connectionString);
			sqlConnection.Open();
			string Query = "UPDATE Users SET name = @Name , email = @Email , password = @Password WHERE Id = @ID";
			SqlCommand command = new SqlCommand (Query , sqlConnection);
			command.Parameters.AddWithValue("@Name", users.name);
			command.Parameters.AddWithValue("@Email", users.email);
			command.Parameters.AddWithValue("@Password", users.password);
			command.Parameters.AddWithValue("@ID", id);
			int dic  = command.ExecuteNonQuery();
			sqlConnection.Close();
			if(dic > 0)
			{
				return Ok(new
				{
					status = "success",
					message = "User update successfuly"
				});
			}
			else
			{
				return NotFound(new
				{
					status = "error",
					message = "user not found"
				});
			}

		}
	}
}

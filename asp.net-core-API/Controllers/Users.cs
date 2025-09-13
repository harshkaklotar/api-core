namespace asp.net_core_API.Controllers
{
	public class Users
	{
		public int Id { get; set; }

		public string name { get; set; }

		public string email { get; set; }

		public string password { get; set; }

		public override string ToString()
		{
			return $"\n Id : {Id} ," +
				   $"\n name : {name} ," +
				   $"\n email : {email} ," +
				   $"\n password : {password} \n";
		}
	}
}

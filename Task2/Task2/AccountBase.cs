internal class Account
{
	public string UserName;
	public int Password;

	public void Login (string UserName, int Password)
	{
		if (UserName == "lorem123" && Password == 123456)
		{
			Console.WriteLine("Login successful");
		}
		else
		{
			Console.WriteLine("Invalid username or password");
		}
	}

}
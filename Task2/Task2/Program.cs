class Program
{ 
	static void Main(string[] args)
	{
		Account account1 = new Account();
		account1.UserName = "lorem123";
		account1.Password = 123456;

		account1.Login(account1.UserName, account1.Password);
		
	}
}

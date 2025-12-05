public class User : Base
{
    public required string Login {get; set;}
    public byte[] PasswordHash {get; set;}
    public byte[] PasswordSalt {get; set;}
}

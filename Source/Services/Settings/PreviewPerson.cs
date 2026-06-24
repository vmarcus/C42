namespace C42.Services;

public sealed class PreviewPerson(string firstName, string lastName, int age)
{
    public string FirstName { get; set; } = firstName;

    public string LastName { get; set; } = lastName;

    public int Age { get; set; } = age;
}

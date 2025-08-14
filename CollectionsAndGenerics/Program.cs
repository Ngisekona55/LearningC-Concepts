
public struct Name
{
    private string fname, mname, lname;

    public Name(string first, string middle, string last)
    {
        fname = first;
        mname = middle;
        lname = last;
    }

    public string FirstName
    {
        get { return fname; }
        set { fname = FirstName; }
    }

    public string MiddleName
    {
        get { return mname; }
        set { mname = MiddleName; }
    }
    public string LastName
    {
        get { return lname; }
        set { lname = LastName; }
    }
    public override string ToString()
    {
        return (string.Format($"{0}{1}{2}", fname, lname, mname));
    }

    public string Initials()
    {
        return string.Format($"{0}{1}{2}", fname.Substring(0, 1), lname.Substring(0, 1), mname.Substring(0, 1));
    }
}

public class NameTest
{
       public static void Main(string[] args)
    {
        Name name = new Name("John", "M.", "Doe");
        string fullName, initials;
        fullName = name.ToString();
        initials = name.Initials();
        Console.WriteLine($"My name is {0}.", fullName);
        Console.WriteLine($"My initials are {0}", initials);
    }
}
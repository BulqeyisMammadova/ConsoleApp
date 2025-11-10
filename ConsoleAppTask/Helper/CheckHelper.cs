using System.Xml.Linq;

namespace ConsoleAppTask.Helper;

public static class CheckHelper
{
    public static bool CheckName(this string name)
    {
        return char.IsUpper(name[0])  && name.Length>=3 ;
    }

    public static bool CheckSurName(this string surName)
    {
        return char.IsUpper (surName[0])  && surName.Length>=3 ;
    }

    public static bool CheckClassName(this string className)
    {
        return className.Length ==5 && className.Substring(0,2).All(char.IsUpper) && className.Substring(2,3).All(char.IsDigit);
    }
}





using System;

namespace IdentifierLib;

public class Identifier
{
    
    public bool ValidateIdentifier(string s)
    {
        char achar;
        bool valid_id = false;

        achar = s[0];
        valid_id = ValidS(achar);

        if (s.Length > 1)
        {
            achar = s[1];
            int i = 1;
            while (i < s.Length - 1)
            {
                achar = s[i];
                if (!ValidF(achar))
                    valid_id = false;
                i++;
            }
        }

        if (valid_id && (s.Length >= 1) && (s.Length < 6))
            return true;
        else
            return false;
    }

    public bool ValidS(char ch)
    {
        if (((ch >= 'A') && (ch <= 'Z'))
            || ((ch >= 'a') && (ch <= 'z')))
            return true;
        else
            return false;
    }

    public bool ValidF(char ch)
    {
        if (((ch >= 'A') && (ch <= 'Z'))
            || ((ch >= 'a') && (ch <= 'z'))
            || ((ch >= '0') && (ch <= '9')))
            return true;
        else
            return false;
    }
}
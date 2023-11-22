namespace VoicePad.Libs;

public static class Utils
{
    private static char[] delimeters = { '\r', '\n', ':', '.', ';', ',' };
    private static bool prvTextIsCmd = false;

    public const String txt = "txt";

    #region Commands
    private class Commands
    {
        public const String Bullet = "Bullet";
    }
    #endregion

    public static String GetPath(String directoryPath, String fileType = "vpd")
    {
        return $"{directoryPath}/VoicePad_{DateTime.Now.ToString()
            .Replace('/', '_')
            .Replace(' ', '@')
            .Replace(':', '_')}.vpd";
    }

    public static String GetPathID(String directoryPath, String fileType = "vpd")
    {
        return $"{directoryPath}/VoicePad_{DateTime.Now.ToString()
            .Replace("/","")
            .Replace(" ", "")
            .Replace(":", "")}.vpd";
    }

    public static long GetHashCode(String path, String fileType = "vpd")
    {
        int start = path.LastIndexOf('_') + 1;
        int end = path.LastIndexOf('.');
        string hashString = path.Substring(start, end - start);
        
        return Int64.Parse(hashString);
    }

    public static String GetTitel(String text, int initialIndex = 0, int length = 32)
    {
        StringBuilder header = new StringBuilder(String.Empty);
        String tmptext = GetSubString(text, initialIndex, length);
        String[] lines = tmptext.Split(Environment.NewLine);

        if (lines.Length <= 0)
        {
            String[] words = tmptext.Split(' ');
            header.Append(words[0]);
            if (words.Length > 0)
            {
                int count = Math.Max(2, words.Length);
                for (int i = 1; i < count; i++)
                {
                    header.Append(' ' + words[i]);
                }
            }
        }
        else
        {
            header.Append(lines[0]);
        }

        return $"{header}";
    }

    public static String GetDiscription(string text, int initialIndex = 32, int length = 64)
    {
        return GetSubString(text, initialIndex, length);
    }

    /// <summary>
    /// Static methode for Writing files to given Storage Path
    /// </summary>
    /// <param name="filePath">Type:<see cref="String"/>; Path to File ie Dir+filename </param>
    /// <param name="text">Type:<see cref="String"/>; File Content </param>
    /// <returns></returns>
    public static bool Write(String filePath, String text)
    {
        if (!File.Exists(filePath))
            return false;

        using (var sw = new StreamWriter(filePath, true, Encoding.UTF8))
        {
            sw.Write(text);
            sw.Flush();
            sw.Close();
        }

        return true;
    }

    public static String ParseText(IList<String> text)
    {
        return text.ToString();
    }

    public static String ParseCmd(String text, IList<String> cmd)
    {
        StringBuilder retCmd = new StringBuilder();
        String FirstCmd = cmd[0];

        switch (FirstCmd)
        {
            case Commands.Bullet:
                retCmd.AppendLine("\u2022 Bullet");
                prvTextIsCmd = true;
                break;
            default:
                prvTextIsCmd = false;
                break;
        }

        return text + retCmd;
    }

    private static String GetSubString(String text, int initialIndex, int length)
    {
        int init = Math.Clamp(initialIndex, 0, text.Length);
        int minLength = Math.Clamp(length, 0, text.Length - init);
        String tmptext = text.Substring(init, minLength);

        if (tmptext.Length != 0)
        {
            if (tmptext.Substring(0, 1) == System.Environment.NewLine)
            {
                tmptext = tmptext.Remove(0, 1);
            }
        }

        return $"{tmptext}";
    }
}
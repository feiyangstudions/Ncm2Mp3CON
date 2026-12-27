using Ncm2Mp3;

namespace Ncm2Mp3CON
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(String.Banner);
            Console.WriteLine();
            if (args.Length != 2)
            {
                Console.WriteLine(String.InvalidArg);
                Console.WriteLine(String.Usage);
                return;
            }
            Environment.CurrentDirectory = Path.GetDirectoryName(args[0]) ?? Environment.CurrentDirectory;
            string inputFile = Path.GetFullPath(args[0]);
            string outputFile = Path.GetFullPath(args[1]);
            if (File.Exists(inputFile))
            {
                if (!File.Exists(outputFile))
                {
                    try
                    {
                        Console.WriteLine(String.TryConvert.Replace("{I}", inputFile).Replace("{O}", outputFile));
                        NcmConverter.Convert(inputFile, outputFile);
                        Console.WriteLine(String.ConvertSucceed.Replace("{I}", inputFile).Replace("{O}", outputFile));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(String.CommonError.Replace("{MESSAGE}", ex.Message));
                    }
                } else if (Directory.Exists(outputFile))
                {
                    Console.WriteLine(String.OutputIsDir.Replace("{O}", outputFile));
                }
                else
                {
                    Console.WriteLine(String.OutputExists.Replace("{O}", outputFile));
                }
            } else if (Directory.Exists(inputFile))
            {
                foreach (string file in Directory.GetFiles(inputFile, "*.ncm", SearchOption.TopDirectoryOnly))
                {
                    var outputFileExt = NcmConverter.ReadTrackInfo(file).Format;
                    var outputFileName = Path.Combine(outputFile, $"{Path.GetFileNameWithoutExtension(file)}.{outputFileExt.ToString().ToLower()}");
                    if (File.Exists(outputFileName))
                    {
                        Console.WriteLine(String.OutputExists.Replace("{O}", outputFileName));
                        continue;
                    } else if (Directory.Exists(outputFileName))
                    {
                        Console.WriteLine(String.OutputIsDir.Replace("{O}", outputFileName));
                        continue;
                    }
                    Console.WriteLine(String.TryConvert.Replace("{I}", file).Replace("{O}", outputFileName));
                    NcmConverter.Convert(file, outputFileName);
                    Console.WriteLine(String.ConvertSucceed.Replace("{I}", file).Replace("{O}", outputFileName));
                }
            }
        }
    }
}
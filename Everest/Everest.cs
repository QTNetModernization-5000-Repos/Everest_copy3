using System;
class Everest{

    public static bool Check(string str)
    {
        var fuji = Activator.CreateInstance(Type.GetType("AWS.Horizon.Fuji.Library, AWS.Horizon.Fuji"));
        var matterhorn = Activator.CreateInstance(Type.GetType("AWS.Horizon.Matterhorn.Library, AWS.Horizon.Matterhorn"));

        // Use reflection to call the Check method
        var fujiResult = (bool)fuji.GetType().GetMethod("Check").Invoke(fuji, new object[] { str });
        var matterhornResult = (bool)matterhorn.GetType().GetMethod("Check").Invoke(matterhorn, new object[] { str });

        return fujiResult || matterhornResult || str == "everest";
    }
    
    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            Console.WriteLine("Check: " + Check(args[0]));
        }
        else
        {
            Console.WriteLine("Please provide an input.");
        }
    }
}
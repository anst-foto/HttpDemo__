using System.Net.Http;
using System.Windows;

namespace HttpDemo;


public partial class App : Application
{
    public static HttpClient HttpClient { get; } = new HttpClient();
}


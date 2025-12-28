using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http.Json;
using System.Windows.Input;

namespace HttpDemo;

public class MainWindowViewModel
{
    //private readonly HttpClient _client;
    
    public ObservableCollection<User> Users { get; set; } = [];
    
    public ICommand GetUsersCommand { get; }

    public MainWindowViewModel()
    {
        GetUsersCommand = new LambdaCommand(async void (_) =>
        {
            try
            {
                const string url = "https://jsonplaceholder.typicode.com/users";
                var users = await App.HttpClient.GetFromJsonAsync<IEnumerable<User>>(url) ??
                            throw new InvalidOperationException("Failed to get users");
                
                Users.Clear();
                foreach (var user in users) Users.Add(user);
            }
            catch (Exception e)
            {
                throw; // TODO handle exception
            }
        });
    }
}
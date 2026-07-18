using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Components.Web;

namespace Senior_Project_NHL
{
    /// <summary>
    /// This class is used to manage the authentication state of the user.
    /// Ref: https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management?view=aspnetcore-9.0&pivots=server
    /// </summary>
    public class AuthState(ProtectedLocalStorage a_protectedLocalStorage)
    {
        public bool IsLoggedIn { get; set; } = false;

        private readonly ProtectedLocalStorage _protectedLocalStorage = a_protectedLocalStorage;

        /// <summary>
        /// Sets the login state of the user.
        /// </summary>
        /// <param name="a_isLoggedIn"> bool: new value for the log in state </param>
        /// <returns> Task, no return </returns>
        public async Task SetLoginStateAsync(bool a_isLoggedIn)
        {
            IsLoggedIn = a_isLoggedIn;
            await _protectedLocalStorage.SetAsync("isLoggedIn", a_isLoggedIn);
        }

        /// <summary>
        /// Updates the login state of the user.
        /// </summary>
        /// <returns> Task, no return </returns>
        public async Task LoadLoginStateAsync()
        {
            var val = await _protectedLocalStorage.GetAsync<bool>("isLoggedIn");
            IsLoggedIn = val.Success && val.Value;
        }
    }

    /// <summary>
    /// This class is used by all pages to check if the user is logged in.
    /// *Redirects to the login page if not.
    /// </summary>
    public class BasePageComponent : ComponentBase
    {
        [Inject] protected AuthState? Auth { get; set; }
        [Inject] protected NavigationManager? NavigationManager { get; set; }
        [Inject] protected ProtectedLocalStorage? ProtectedLocalStore { get; set; }

        protected bool m_statusLoaded = false;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender && Auth != null && NavigationManager != null)
            {
                /* After the page renders, user log-in state is loaded */
                await Auth.LoadLoginStateAsync();
                m_statusLoaded = true;

                /* If the user is not logged in, redirect to the login page */
                if (!Auth.IsLoggedIn)
                {
                    NavigationManager.NavigateTo("/Login", forceLoad: true);
                }
                else
                {
                    StateHasChanged();
                }
            }
        }

        /// <summary>
        /// Logs user out and redirects to the login page
        /// </summary>
        /// <param name="e"> Mouse click event </param>
        /// <returns> Task, no return </returns>
        public async Task LogOut(MouseEventArgs e)
        {
            if (Auth != null && NavigationManager != null) {
                await Auth.SetLoginStateAsync(false);
                NavigationManager.NavigateTo("/Login", forceLoad: true);
            }
        }
    }

    /// <summary>
    /// Set of queries to be used for the password table in database.
    /// </summary>
    public class PasswordDB
    {
        /// <summary>
        /// Creates the table for the hashed password if it does not exist.
        /// </summary>
        /// <returns> string table creation query </returns>
        public static string getTableCreation(){
            return @"
                IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AdminLogin')
                CREATE TABLE AdminLogin (
                    Id INT PRIMARY KEY IDENTITY,
                    HashedPassword NVARCHAR(255) NOT NULL
                );"; }

        /// <summary>
        /// Insert query for the hashed password.
        /// </summary>
        /// <param name="a_hashedPassword"> string: hashed password string </param>
        /// <returns> string password insert query </returns>
        public static string InsertPasswordQuery()
        {
            return $@"INSERT INTO AdminLogin (HashedPassword) VALUES (@hash);";
        }

        /// <summary>
        /// Select query for the hashed password.
        /// </summary>
        /// <returns> string query for finding instance of password </returns>
        public static string CheckPasswordCount(){return @"SELECT COUNT(*) FROM AdminLogin;"; }

        /// <summary>
        /// Select query for the hashed password. Parameterized for validation.
        /// </summary>
        /// <returns> string query for password validation</returns>
        public static string ComparePassword()
        {
            return $@"SELECT TOP(1) COUNT(*) FROM AdminLogin WHERE HashedPassword = @hash;";
        }



    }


}

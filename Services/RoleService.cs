namespace MVCbase.NET.Services
{
    /// <summary>
    /// Role service - mirrors PHP's core/Roles.php.
    /// Checks if the current user has a specific role.
    /// </summary>
    public class RoleService
    {
        private readonly AuthService _auth;

        public RoleService(AuthService auth)
        {
            _auth = auth;
        }

        /// <summary>
        /// Check if user has a specific role - mirrors Roles::hasRole($role)
        /// </summary>
        public bool HasRole(string role)
        {
            var user = _auth.GetUser();
            return user != null && user.Role == role;
        }
    }
}

using Microsoft.AspNetCore.Authorization;
namespace Task_Manager.Authorization
{
    public class PermissionRequirement:IAuthorizationRequirement
    {
        public string Permission { get; }
        public PermissionRequirement(string permission)
        {
            permission = permission;
        }
    }
}

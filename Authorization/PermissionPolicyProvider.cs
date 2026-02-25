using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
namespace Task_Manager.Authorization
{
    public class PermissionPolicyProvider:DefaultAuthorizationPolicyProvider
    {
        public PermissionPolicyProvider(IOptions<AuthorizationOptions> options):base(options)
        {
            
        }
        public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyname)
        {
            if(policyname.StartsWith("permission:"))
            {
                var permissionn = policyname.Substring("Permission:".Length);
                var policy = new AuthorizationPolicyBuilder()
                    .AddRequirements(new PermissionRequirement(permissionn))
                    .Build();
                return Task.FromResult(policy);
            }
            return base.GetPolicyAsync(policyname);
        }
    }
}

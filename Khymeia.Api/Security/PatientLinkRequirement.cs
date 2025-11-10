using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;

namespace Khymeia.Api.Security;

public sealed class PatientLinkRequirement : IAuthorizationRequirement { }

public sealed class PatientLinkHandler : AuthorizationHandler<PatientLinkRequirement>
{
    private readonly IHttpContextAccessor _http;
    private readonly IDoctorPatientLinkRepository _repo;

    public PatientLinkHandler(IHttpContextAccessor http, IDoctorPatientLinkRepository repo)
    {
        _http = http;
        _repo = repo;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PatientLinkRequirement requirement)
    {
        // Bypass per StructAdmin / SuperAdmin
        if (context.User.IsInRole("StructAdmin") || context.User.IsInRole("SuperAdmin"))
        {
            context.Succeed(requirement);
            return;
        }

        // Solo i Doctors devono essere linkati al paziente
        if (!context.User.IsInRole("Doctor")) return;

        var oid = context.User.FindFirst("oid")?.Value; // Entra ObjectId
        if (string.IsNullOrEmpty(oid)) return;

        var route = _http.HttpContext?.GetRouteData();
        if (route?.Values.TryGetValue("id", out var idObj) != true) return;
        if (!int.TryParse(idObj?.ToString(), out var patientUserId)) return;

        var linked = await _repo.ExistsDoctorPatientLinkAsync(oid, patientUserId);
        if (linked) context.Succeed(requirement);
    }
}

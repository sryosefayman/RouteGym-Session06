using AutoMapper;
using RouteGym.Models;
using RouteGym.ViewModels;

namespace RouteGym.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {

        CreateMap<Member, MemberViewModel>();

        CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToString("dd MMM yyyy")))
            .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber}, {s.Address.Street}, {s.Address.City}"))
            .ForMember(d => d.PlanName, o => o.MapFrom((s, _) => CurrentMembership(s)?.Plan.Name))
            .ForMember(d => d.MembershipStatus, o => o.MapFrom((s, _) => StatusOf(CurrentMembership(s))))
            .ForMember(d => d.MembershipStartDate, o => o.MapFrom((s, _) => CurrentMembership(s)?.StartDate.ToString("dd MMM yyyy")))
            .ForMember(d => d.MembershipEndDate, o => o.MapFrom((s, _) => CurrentMembership(s)?.EndDate.ToString("dd MMM yyyy")));

        CreateMap<Membership, MembershipViewModel>()
            .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.Name))
            .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plan.Name))
            .ForMember(d => d.RemainingDays, o => o.MapFrom(s => s.EndDate > DateTime.Now ? (int)Math.Ceiling((s.EndDate - DateTime.Now).TotalDays) : 0))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.EndDate <= DateTime.Now ? "Expired" : (s.StartDate > DateTime.Now ? "Upcoming" : "Active")));

        CreateMap<Plan, PlanViewModel>();
        CreateMap<Plan, UpdatePlanViewModel>()
            .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Name));

        CreateMap<UpdatePlanViewModel, Plan>()
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.Ignore());

        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToString("dd MMM yyyy")))
            .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber}, {s.Address.Street}, {s.Address.City}"));
        CreateMap<CreateTrainerViewModel, Trainer>()
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber!.Value,
                Street = s.Street,
                City = s.City
            }))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth!.Value));
        CreateMap<Trainer, TrainerToUpdateViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));
        CreateMap<TrainerToUpdateViewModel, Trainer>()
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.Address, o => o.Ignore())
            .AfterMap((s, d) =>
            {
                d.Address.BuildingNumber = s.BuildingNumber!.Value;
                d.Address.Street = s.Street;
                d.Address.City = s.City;
            });

        CreateMap<Session, SessionViewModel>()
            .ForMember(d => d.TrainerName, o => o.MapFrom(s => s.Trainer.Name))
            .ForMember(d => d.Duration, o => o.MapFrom(s => s.EndDate - s.StartDate))
            .ForMember(d => d.TimeRangeDisplay, o => o.MapFrom(s => s.StartDate.ToString("hh:mm tt") + " - " + s.EndDate.ToString("hh:mm tt")))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.StartDate > DateTime.Now ? "Upcoming" : (s.EndDate > DateTime.Now ? "Ongoing" : "Completed")));
        CreateMap<CreateSessionViewModel, Session>()
            .ForMember(d => d.StartDate, o => o.MapFrom(s => s.StartDate!.Value))
            .ForMember(d => d.EndDate, o => o.MapFrom(s => s.EndDate!.Value));
        CreateMap<Session, UpdateSessionViewModel>();
        CreateMap<UpdateSessionViewModel, Session>()
            .ForMember(d => d.StartDate, o => o.MapFrom(s => s.StartDate!.Value))
            .ForMember(d => d.EndDate, o => o.MapFrom(s => s.EndDate!.Value));

        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber!.Value,
                Street = s.Street,
                City = s.City
            }))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth!.Value));

        CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

        CreateMap<UpdateMemberViewModel, Member>()
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.Address, o => o.Ignore())
            .AfterMap((s, d) =>
            {
                d.Address.BuildingNumber = s.BuildingNumber!.Value;
                d.Address.Street = s.Street;
                d.Address.City = s.City;
            });
    }

    private static Membership? CurrentMembership(Member member) =>
        member.Memberships
              .Where(ms => ms.EndDate > DateTime.Now)
              .OrderBy(ms => ms.StartDate)
              .FirstOrDefault();

    private static string? StatusOf(Membership? ms) =>
        ms is null ? null : (ms.StartDate > DateTime.Now ? "Upcoming" : "Active");
}

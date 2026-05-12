using DDDNET.Domain.AggregatesModel.RoleAggregate;

namespace DDDNET.Domain.DomainEvents.RoleEvents;

public record RoleInfoChangedDomainEvent(Role Role) : IDomainEvent;
public record RolePermissionChangedDomainEvent(Role Role) : IDomainEvent;

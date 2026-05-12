using DDDNET.Domain.AggregatesModel.DeptAggregate;

namespace DDDNET.Domain.DomainEvents.DeptEvents;

/// <summary>
/// 部门信息变更领域事件
/// </summary>
public record DeptInfoChangedDomainEvent(Dept Dept) : IDomainEvent;

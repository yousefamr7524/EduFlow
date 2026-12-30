using EduFlow.Application.Interfaces.UnitOfWork;
using EduFlow.Infrastructure.Features.WaitingList.Queries;
using MediatR;

public class GetStudentWaitingListPositionsQueryHandler
    : IRequestHandler<GetStudentWaitingListPositionsQuery, IEnumerable<StudentWaitingListPositionDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStudentWaitingListPositionsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<StudentWaitingListPositionDto>> Handle(
        GetStudentWaitingListPositionsQuery request,
        CancellationToken cancellationToken)
    {
        // 1️⃣ Get all student entries مباشرة (بدون session = 0 ❌)
        var studentEntries = await _unitOfWork.WaitingList
            .GetByStudentIdAsync(request.StudentId);

        if (studentEntries == null || !studentEntries.Any())
            return new List<StudentWaitingListPositionDto>();

        var results = new List<StudentWaitingListPositionDto>();

        foreach (var entry in studentEntries)
        {
            // 2️⃣ Get session مرة واحدة فقط
            var session = await _unitOfWork.Sessions
                .GetByIdAsync(entry.SessionId);

            if (session == null)
                continue;

            // 3️⃣ Get queue count لكل session
            var sessionQueue = await _unitOfWork.WaitingList
                .GetWaitingListBySessionIdAsync(entry.SessionId);

            results.Add(new StudentWaitingListPositionDto
            {
                SessionId = entry.SessionId,
                SessionTitle = session.Title,
                SessionDateTime = session.DateTime,
                QueuePosition = entry.QueuePosition,
                TotalInQueue = sessionQueue.Count()
            });
        }

        return results;
    }
}
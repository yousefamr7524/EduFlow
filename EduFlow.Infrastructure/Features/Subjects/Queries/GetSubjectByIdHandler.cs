using EduFlow.Application.Interfaces.Repositories;
using MediatR;

namespace EduFlow.Infrastructure.Features.Subjects.Queries
{
    public class GetSubjectByIdHandler : IRequestHandler<GetSubjectByIdQuery, SubjectDto>
    {
        private readonly ISubjectRepository _subjectRepository;

        public GetSubjectByIdHandler(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        public async Task<SubjectDto> Handle(GetSubjectByIdQuery request, CancellationToken cancellationToken)
        {
            var subject = await _subjectRepository.GetByIdAsync(request.Id);

            if (subject == null || subject.IsDeleted)
                throw new Exception("Subject not found");

            return new SubjectDto(subject.Id, subject.Name, subject.Description);
        }
    }
}
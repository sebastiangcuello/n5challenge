using AutoMapper;
using MediatR;
using N5Challenge.Application.DTOs;
using N5Challenge.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

namespace N5Challenge.Application.Features.Permissions.Queries
{
    public class GetPermissionsQuery : IRequest<IEnumerable<PermissionDto>>
    {
    }

    public class GetPermissionsQueryHandler : IRequestHandler<GetPermissionsQuery, IEnumerable<PermissionDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IKafkaProducer _kafkaProducer;
        private readonly ILogger<GetPermissionsQueryHandler> _logger;

        public GetPermissionsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IKafkaProducer kafkaProducer, ILogger<GetPermissionsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _kafkaProducer = kafkaProducer;
            _logger = logger;
        }

        public async Task<IEnumerable<PermissionDto>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
        {
            var permissions = await _unitOfWork.Permissions.GetAllAsync(cancellationToken);
            
            var operationMessage = new OperationMessage
            {
                Id = Guid.NewGuid(),
                NameOperation = "get"
            };
            await _kafkaProducer.ProduceAsync("permissions_topic", operationMessage.Id.ToString(), operationMessage, cancellationToken);

            return _mapper.Map<IEnumerable<PermissionDto>>(permissions);
        }
    }
}

using AutoMapper;
using MediatR;
using N5Challenge.Application.DTOs;
using N5Challenge.Domain.Entities;
using N5Challenge.Domain.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

namespace N5Challenge.Application.Features.Permissions.Commands
{
    public class RequestPermissionCommand : IRequest<PermissionDto>
    {
        public CreatePermissionDto PermissionDto { get; set; }

        public RequestPermissionCommand(CreatePermissionDto permissionDto)
        {
            PermissionDto = permissionDto;
        }
    }

    public class RequestPermissionCommandHandler : IRequestHandler<RequestPermissionCommand, PermissionDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IKafkaProducer _kafkaProducer;
        private readonly IElasticSearchService _elasticSearchService;
        private readonly ILogger<RequestPermissionCommandHandler> _logger;

        public RequestPermissionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IKafkaProducer kafkaProducer, IElasticSearchService elasticSearchService, ILogger<RequestPermissionCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _kafkaProducer = kafkaProducer;
            _elasticSearchService = elasticSearchService;
            _logger = logger;
        }

        public async Task<PermissionDto> Handle(RequestPermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = _mapper.Map<Permission>(request.PermissionDto);
            await _unitOfWork.Permissions.AddAsync(permission, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            // Kafka Message
            var operationMessage = new OperationMessage
            {
                Id = Guid.NewGuid(),
                NameOperation = "request"
            };
            await _kafkaProducer.ProduceAsync("permissions_topic", operationMessage.Id.ToString(), operationMessage, cancellationToken);

            // Index to Elasticsearch
            await _elasticSearchService.IndexPermissionAsync(permission, cancellationToken);

            return _mapper.Map<PermissionDto>(permission);
        }

    }
}

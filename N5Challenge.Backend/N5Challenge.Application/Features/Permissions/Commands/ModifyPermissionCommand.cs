using AutoMapper;
using MediatR;
using N5Challenge.Application.DTOs;
using N5Challenge.Domain.Entities;
using N5Challenge.Domain.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace N5Challenge.Application.Features.Permissions.Commands
{
    public class ModifyPermissionCommand : IRequest<PermissionDto>
    {
        public UpdatePermissionDto PermissionDto { get; set; }

        public ModifyPermissionCommand(UpdatePermissionDto permissionDto)
        {
            PermissionDto = permissionDto;
        }
    }

    public class ModifyPermissionCommandHandler : IRequestHandler<ModifyPermissionCommand, PermissionDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IKafkaProducer _kafkaProducer;
        private readonly IElasticSearchService _elasticSearchService;
        private readonly ILogger<ModifyPermissionCommandHandler> _logger;

        public ModifyPermissionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IKafkaProducer kafkaProducer, IElasticSearchService elasticSearchService, ILogger<ModifyPermissionCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _kafkaProducer = kafkaProducer;
            _elasticSearchService = elasticSearchService;
            _logger = logger;
        }

        public async Task<PermissionDto> Handle(ModifyPermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = await _unitOfWork.Permissions.GetByIdAsync(request.PermissionDto.Id, cancellationToken);
            if (permission == null)
            {
                throw new KeyNotFoundException($"Permission with Id {request.PermissionDto.Id} not found"); 
            }

            _mapper.Map(request.PermissionDto, permission);
            _unitOfWork.Permissions.Update(permission);
            await _unitOfWork.CompleteAsync(cancellationToken);

            // Kafka Message
            var operationMessage = new OperationMessage
            {
                Id = Guid.NewGuid(),
                NameOperation = "modify"
            };
            await _kafkaProducer.ProduceAsync("permissions_topic", operationMessage.Id.ToString(), operationMessage, cancellationToken);

            // Index to Elasticsearch
            await _elasticSearchService.IndexPermissionAsync(permission, cancellationToken);

            return _mapper.Map<PermissionDto>(permission);
        }

    }
}

using AutoMapper;
using CreditFlow.BussinesLogic.Dtos.Collections;
using CreditFLow.Domain.Entities;
namespace CreditFlow.BussinesLogic.Profiles
{
    public class CollectionProfile : Profile 
    { 
        public CollectionProfile() 
        { 
            CreateMap<CollectionAction, CollectionActionResponseDto>(); 
            CreateMap<CreateCollectionActionDto, CollectionAction>(); 
        } 
    }
}

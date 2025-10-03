using App.DTO;
using App.Models;
using AutoMapper;

namespace App.Mappers;

public class MapperProfile: Profile
{
    public MapperProfile()
    {
        //Mapper produit
        CreateMap<ProduitDTO, Produit>();
        CreateMap<Produit, ProduitDTO>()
            .ForMember(dest => dest.NomMarque, opt => opt.MapFrom(src => src.MarqueNavigation.NomMarque))
            .ForMember(dest => dest.NomTypeProduit, opt => opt.MapFrom(src => src.TypeProduitNavigation.NomTypeProduit));
        
        //Mapper detail produit
        CreateMap<DetailProduitDTO, Produit>();
        CreateMap<Produit, DetailProduitDTO>()
            .ForMember(dest => dest.NomMarque, opt => opt.MapFrom(src => src.MarqueNavigation.NomMarque))
            .ForMember(dest => dest.NomTypeProduit, opt => opt.MapFrom(src => src.TypeProduitNavigation.NomTypeProduit));
        
        //Mapper marque
        CreateMap<MarqueDTO, Marque>();
        CreateMap<Marque, MarqueDTO>();
        
        //Mapper typeProduit
        CreateMap<TypeProduitDTO, TypeProduit>();
        CreateMap<TypeProduit, TypeProduitDTO>();
    } 
}
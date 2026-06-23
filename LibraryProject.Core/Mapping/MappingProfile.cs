using AutoMapper;
using LibraryProject.Core.Models;
using LibraryProject.Core.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryProject.Core.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookResource>().ReverseMap();
            CreateMap<Member, MemberResource>().ReverseMap();
            CreateMap<Loan, LoanResource>()
    .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.Book.Title))
    .ForMember(dest => dest.BookAuthor, opt => opt.MapFrom(src => src.Book.Author))
    .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.FullName))
    .ReverseMap();
        }
    }
}

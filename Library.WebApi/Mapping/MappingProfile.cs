using AutoMapper;
using Library.EntityLayer.Entities;
using Library.DtoLayer.Announcements;
using Library.DtoLayer.NewsletterSubscribers;
using Library.DtoLayer.Members;
using Library.DtoLayer.Books;
using Library.DtoLayer.Categorys;
using Library.DtoLayer.Borrows;


namespace Library.WebApi.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookDto>();
            CreateMap<BookAddDto, Book>();
            CreateMap<BookUpdateDto, Book>();

            CreateMap<Announcement, AnnouncementDto>();
            CreateMap<AnnouncementAddDto, Announcement>();
            CreateMap<AnnouncementUpdateDto, Announcement>();

            CreateMap<Category, CategoryDto>();
            CreateMap<CategoryAddDto, Category>();
            CreateMap<CategoryUpdateDto, Category>();

            CreateMap<Member, MemberDto>();
            CreateMap<MemberAddDto, Member>();
            CreateMap<MemberUpdateDto, Member>();
            
            CreateMap<NewsletterSubscriber, NewsletterSubscriberDto>();
            CreateMap<NewsletterSubscriberAddDto, NewsletterSubscriber>();
            CreateMap<NewsletterSubscriberUpdateDto,NewsletterSubscriber>();

            CreateMap<Borrow,BorrowDto>();
            CreateMap<BorrowAddDto, Borrow>();
          


        }
    }
}

using LibraryProject.Core.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using LibraryProject.Core.IRepository;
using LibraryProject.Core.IServices;
using LibraryProject.Core.Models;
using LibraryProject.Core.Resources;

namespace LibraryProject.Service
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        // שליפת כל החברים
        public async Task<IEnumerable<MemberResource>> GetAllAsync()
        {
            var members = await _memberRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<MemberResource>>(members);
        }

        // שליפת חבר לפי ID
        public async Task<MemberResource> GetByIdAsync(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);
            if (member == null)
                throw new Exception("החבר לא נמצא");
            return _mapper.Map<MemberResource>(member);
        }

        // הוספת חבר חדש
        public async Task AddAsync(MemberResource memberResource)
        {
            var member = _mapper.Map<Member>(memberResource);
            await _memberRepository.AddAsync(member);
        }

        // עדכון פרטי חבר
        public async Task UpdateAsync(int id, MemberResource memberResource)
        {
            var member = await _memberRepository.GetByIdAsync(id);
            if (member == null)
                throw new Exception("החבר לא נמצא");

            member.FullName = memberResource.FullName;
            member.Email = memberResource.Email;
            member.PhoneNumber = memberResource.PhoneNumber;

            await _memberRepository.UpdateAsync(member);
        }

        // מחיקת חבר — עם בדיקה שאין ספרים מושאלים!
        public async Task DeleteAsync(int id)
        {
            var hasLoans = await _memberRepository.HasActiveLoansAsync(id);
            if (hasLoans)
                throw new Exception("לא ניתן למחוק חבר עם ספרים מושאלים");

            await _memberRepository.DeleteAsync(id);
        }
    }
}

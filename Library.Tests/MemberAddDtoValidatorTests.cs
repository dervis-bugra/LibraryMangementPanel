using FluentValidation.TestHelper;
using Library.DtoLayer.Members;
using Library.WebApi.Validators;

namespace Library.Tests
{
    public class MemberAddDtoValidatorTests
    {
        private readonly MemberAddDtoValidator _validator = new MemberAddDtoValidator();

        private static MemberAddDto GecerliUye() => new MemberAddDto
        {
            FullName = "Ayşe Yılmaz",
            Email = "ayse@example.com",
            Phone = "05320000001",
            MembershipDate = DateTime.Now.AddDays(-1)
        };

        [Fact]
        public void Validate_GecerliUye_HataVermez()
        {
            var result = _validator.Validate(GecerliUye());
            Assert.True(result.IsValid);
        }

        [Fact]
        public void Validate_TelefonDokuzRakamsa_TelefonAlaniHataVerir()
        {
            var uye = GecerliUye();
            uye.Phone = "050000000";   // 9 rakam
            var result = _validator.TestValidate(uye);
            result.ShouldHaveValidationErrorFor(x => x.Phone);
        }

        [Fact]
        public void Validate_UyelikTarihiGelecektense_TarihAlaniHataVerir()
        {
            var uye = GecerliUye();
            uye.MembershipDate = DateTime.Now.AddDays(1);   // yarın
            var result = _validator.TestValidate(uye);
            result.ShouldHaveValidationErrorFor(x => x.MembershipDate);
        }
    }
}
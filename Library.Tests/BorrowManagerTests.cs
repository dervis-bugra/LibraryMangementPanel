using Moq;
using Library.BusinessLayer.Concrete;
using Library.DataAccsessLayer.Abstarct;
using Library.EntityLayer.Entities;
using System.Formats.Asn1;
namespace Library.Tests
{
    public class BorrowManagerTests
    {
        [Fact]
        public async Task TBorrowBookAsync_KitapZatenOduncteyse_ExceptionFirlatir()
        {
            var mock = new Mock<IBorrowDal>();
            mock.Setup(x => x.  GetActiveBorrowByBookAsync(It.IsAny<int>())).ReturnsAsync(new Borrow());
            await Assert.ThrowsAsync<Exception>(async () => await new BorrowManager(mock.Object).TBorrowBookAsync(new Borrow()));
        }
        [Fact]
        public async Task TBorrowBookAsync_KitapMusaitse_OduncKaydiEklenir()
        {
            var mock = new Mock<IBorrowDal>();
            mock.Setup(x => x.GetActiveBorrowByBookAsync(It.IsAny<int>())).ReturnsAsync((Borrow?)null);
            await new BorrowManager(mock.Object).TBorrowBookAsync(new Borrow());
            mock.Verify(x => x.InsertAsync(It.IsAny<Borrow>()), Times.Once);

        }
        [Fact]
        public async Task TReturnBookAsync_KayitBulunamazsa_ExceptionFirlatir()
        {
            var mock = new Mock<IBorrowDal>();
            mock.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Borrow)null!);
            await Assert.ThrowsAsync<Exception>(async () => await new BorrowManager(mock.Object).TReturnBookAsync(1));
            mock.Verify(x => x.UpdateAsync(It.IsAny<Borrow>()), Times.Never);
        }
        [Fact]
        public async Task TReturnBookAsync_KitapZatenIadeEdilmisse_ExceptionFirlatir()
        {
            var mock = new Mock<IBorrowDal>();
            var borrow = new Borrow { BorrowId = 1, BookId = 1, MemberID = 1, ReturnDate = DateTime.Now };
            mock.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(borrow);
            await Assert.ThrowsAsync<Exception>(async () => await new BorrowManager(mock.Object).TReturnBookAsync(1));
            mock.Verify(x => x.UpdateAsync(It.Is<Borrow>(b => b.ReturnDate != null)), Times.Never);
        }
        [Fact]
        public async Task TReturnBookAsync_KitapIadeEdilmemisse_IadeKaydiGuncellenir()
        {
            var mock = new Mock<IBorrowDal>();
            var borrow = new Borrow { ReturnDate = null };
            mock.Setup(x => x.GetByIdAsync(It.IsAny<int>())).ReturnsAsync(borrow);
            await new BorrowManager(mock.Object).TReturnBookAsync(1);
            mock.Verify(x => x.UpdateAsync(It.Is<Borrow>(b => b.ReturnDate != null)), Times.Once);
        }
    }
}

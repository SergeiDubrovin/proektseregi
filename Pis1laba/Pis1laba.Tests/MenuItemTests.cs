using Xunit;

namespace Pis1laba.Tests
{
    public class MenuItemTests
    {
        [Fact]
        public void Constructor_SetsTitle()
        {
            var item = new MenuItem("Пункт", () => { });
            Assert.Equal("Пункт", item.Title);
        }

        [Fact]
        public void Run_CallsAction()
        {
            bool called = false;
            var item = new MenuItem("A", () => called = true);
            item.Run();
            Assert.True(called);
        }

        [Fact]
        public void Run_CallsActionEveryTime()
        {
            int count = 0;
            var item = new MenuItem("A", () => count++);
            item.Run();
            item.Run();
            item.Run();
            Assert.Equal(3, count);
        }
    }
}
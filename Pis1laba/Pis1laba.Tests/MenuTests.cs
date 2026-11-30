using Xunit;

namespace Pis1laba.Tests
{
    [Collection("Console")]
    public class MenuTests
    {
        [Fact]
        public void Run_ShowsAllItems_AndExitLine()
        {
            // 2 пункта → "Выход" = 3
            using var scope = new ConsoleScope("3\n");
            var menu = new Menu();
            menu.Add("A", () => { });
            menu.Add("B", () => { });

            menu.Run();

            var output = scope.Out.ToString();
            Assert.Contains("1. A", output);
            Assert.Contains("2. B", output);
            Assert.Contains("3. Выход", output);
        }

        [Fact]
        public void Run_ExecutesSelectedAction()
        {
            // 1 пункт → "Выход" = 2; ввод: 1 (выполнить), затем 2 (выход)
            bool called = false;
            using var scope = new ConsoleScope("1\n2\n");
            var menu = new Menu();
            menu.Add("A", () => called = true);

            menu.Run();

            Assert.True(called);
        }

        [Fact]
        public void Run_Exits_WhenExitNumberChosen()
        {
            // 1 пункт → "Выход" = 2
            using var scope = new ConsoleScope("2\n");
            var menu = new Menu();
            menu.Add("A", () => { });

            menu.Run();

            Assert.Contains("Пока!", scope.Out.ToString());
        }

        [Fact]
        public void Run_ExitsImmediately_WhenEmptyAndChoose1()
        {
            // 0 пунктов → "Выход" = 1
            using var scope = new ConsoleScope("1\n");
            var menu = new Menu();

            menu.Run();

            Assert.Contains("Выход", scope.Out.ToString());
            Assert.Contains("Пока!", scope.Out.ToString());
        }

        [Fact]
        public void Run_ExecutesCorrectItem_AmongMany()
        {
            // 3 пункта → "Выход" = 4; ввод: 2 (выполнить B), затем 4
            string executed = null;
            using var scope = new ConsoleScope("2\n4\n");
            var menu = new Menu();
            menu.Add("A", () => executed = "A");
            menu.Add("B", () => executed = "B");
            menu.Add("C", () => executed = "C");

            menu.Run();

            Assert.Equal("B", executed);
        }

        [Fact]
        public void Run_ExecutesMultipleActionsInOrder()
        {
            // 2 пункта → "Выход" = 3; ввод: 1, 2, 3
            var calls = new List<string>();
            using var scope = new ConsoleScope("1\n2\n3\n");
            var menu = new Menu();
            menu.Add("A", () => calls.Add("A"));
            menu.Add("B", () => calls.Add("B"));

            menu.Run();

            Assert.Equal(new[] { "A", "B" }, calls);
        }
    }
}
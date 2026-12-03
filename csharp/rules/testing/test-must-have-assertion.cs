using System;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Shouldly;

namespace Thruput.Semgrep.Tests
{
    public class Lead
    {
        public DateTime? ClosedAt { get; set; }
        public string Name { get; set; }
    }

    public class AssertionTests
    {
        // ruleid: csharp-test-must-have-assertion
        [Fact]
        public void TestWithoutAssertion()
        {
            var service = new CalculatorService();
            service.DoCalculation(10);
        }

        // ruleid: csharp-test-must-have-assertion
        [Fact]
        public async Task TestAsyncWithoutAssertion()
        {
            var service = new CalculatorService();
            await service.DoCalculationAsync(10);
        }

        // ruleid: csharp-test-must-have-assertion
        [Fact]
        public void TestExpressionWithoutAssertion() => new CalculatorService().DoCalculation(10);

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithAssertEqual()
        {
            var service = new CalculatorService();
            var result = service.DoCalculation(10);
            Assert.Equal(20, result);
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithFluentAssertions()
        {
            var service = new CalculatorService();
            var result = service.DoCalculation(10);
            result.Should().Be(20);
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithShouldBeNullProperty()
        {
            var lead = new Lead { ClosedAt = null, Name = "Test" };
            lead.ClosedAt.ShouldBeNull();
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithShouldThrow()
        {
            var service = new CalculatorService();
            Should.Throw<ArgumentException>(() => service.DoCalculation(-1));
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public async Task TestWithShouldThrowAsync()
        {
            var service = new CalculatorService();
            await Should.ThrowAsync<ArgumentException>(async () => await service.DoCalculationAsync(-1));
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithMockVerify()
        {
            var mock = new Mock<IDisposable>();
            mock.Object.Dispose();
            mock.Verify(x => x.Dispose(), Times.Once);
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public async Task TestAsyncWithMockVerify()
        {
            var mock = new Mock<IDisposable>();
            mock.Object.Dispose();
            await Task.Yield();
            mock.Verify(x => x.Dispose(), Times.Once);
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithMockVerifyAll()
        {
            var mock = new Mock<IDisposable>();
            mock.Object.Dispose();
            mock.VerifyAll();
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithMockVerifyNoOtherCalls()
        {
            var mock = new Mock<IDisposable>();
            mock.Object.Dispose();
            mock.VerifyNoOtherCalls();
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithMockVerifyGet()
        {
            var mock = new Mock<Lead>();
            var name = mock.Object.Name;
            mock.VerifyGet(x => x.Name);
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithMockVerifySet()
        {
            var mock = new Mock<Lead>();
            mock.Object.Name = "Test";
            mock.VerifySet(x => x.Name = "Test");
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithStaticMockVerify()
        {
            var mock = new Mock<IDisposable>();
            mock.Object.Dispose();
            Mock.Verify(mock);
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithShouldBeGreaterThan()
        {
            var result = 10;
            result.ShouldBeGreaterThan(5);
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithShouldStartWith()
        {
            var text = "sample";
            text.ShouldStartWith("sam");
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestWithShouldSatisfyAllConditions()
        {
            var lead = new Lead { Name = "Test" };
            lead.ShouldSatisfyAllConditions();
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public async Task TestWithShouldThrowAsyncExtension()
        {
            Func<Task> action = () => Task.FromException(new InvalidOperationException());
            await action.ShouldThrowAsync<InvalidOperationException>();
        }

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestExpressionWithShouldThrow() => Should.Throw<ArgumentException>(() => new CalculatorService().DoCalculation(-1));

        // ok: csharp-test-must-have-assertion
        [Fact]
        public Task TestExpressionWithShouldThrowAsyncTask() => Should.ThrowAsync<ArgumentException>(() => new CalculatorService().DoCalculationAsync(-1));

        // ok: csharp-test-must-have-assertion
        [Fact]
        public async Task TestExpressionWithShouldThrowAsyncAwait() => await Should.ThrowAsync<ArgumentException>(() => new CalculatorService().DoCalculationAsync(-1));

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestExpressionWithAssertEqual() => Assert.Equal(20, new CalculatorService().DoCalculation(10));

        // ok: csharp-test-must-have-assertion
        [Fact]
        public void TestExpressionWithMockVerify() => new Mock<IDisposable>().Verify(x => x.Dispose());
    }

    public class CalculatorService
    {
        public int DoCalculation(int x)
        {
            if (x < 0) throw new ArgumentException();
            return x * 2;
        }

        public Task<int> DoCalculationAsync(int x)
        {
            if (x < 0) throw new ArgumentException();
            return Task.FromResult(x * 2);
        }
    }
}

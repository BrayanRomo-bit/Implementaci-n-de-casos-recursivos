using Implementación_de_casos_recursivos.DynamicMemory;
using Implementación_de_casos_recursivos.Models;

namespace Implementación_de_casos_recursivos.Services
{
    public sealed class DepthBenchmarkService
    {
        public async Task<IReadOnlyList<RecursionMetrics>> RunDepthAnalysisAsync(
            int minDepth,
            int maxDepth,
            bool recordMoves,
            IProgress<RecursionMetrics>? progress = null,
            CancellationToken cancellationToken = default)
        {
            if (minDepth < 1 || maxDepth < minDepth || maxDepth > DynamicHanoiSolver.MaxSupportedDisks)
            {
                throw new ArgumentOutOfRangeException(nameof(maxDepth), $"El rango de profundidad debe estar entre 1 y {DynamicHanoiSolver.MaxSupportedDisks}.");
            }

            return await Task.Run(() =>
            {
                List<RecursionMetrics> results = new List<RecursionMetrics>();
                DynamicHanoiSolver solver = new DynamicHanoiSolver();

                solver.Solve(1, false, cancellationToken);

                for (int depth = minDepth; depth <= maxDepth; depth++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    RecursionMetrics metrics = solver.Solve(depth, recordMoves, cancellationToken);
                    results.Add(metrics);
                    progress?.Report(metrics);
                }

                return (IReadOnlyList<RecursionMetrics>)results;
            }, cancellationToken);
        }
    }
}

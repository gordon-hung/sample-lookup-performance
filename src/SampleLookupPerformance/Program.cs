// See https://aka.ms/new-console-template for more information
using BenchmarkDotNet.Running;

using SampleLookupPerformance.Benchmarks;

BenchmarkRunner.Run<MenuBenchmark>();
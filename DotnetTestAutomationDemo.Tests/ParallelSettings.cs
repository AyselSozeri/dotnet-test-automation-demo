[assembly: Parallelizable(ParallelScope.Fixtures)]     // Farklı test sınıfları aynı anda çalışabilir
[assembly: LevelOfParallelism(4)]                      // En fazla 4 tanesi birden
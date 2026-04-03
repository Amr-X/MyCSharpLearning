// Messy but works
Thread.CurrentThread.Name = "Main Thread";
CSVReader reader = new(filePath: "data.csv", chunkSize: 100);
reader.Read();

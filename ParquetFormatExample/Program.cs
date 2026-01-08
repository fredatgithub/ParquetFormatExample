using System;
using System.IO;
using System.Threading.Tasks;
using Parquet;
using Parquet.Data;
using Parquet.Schema;

namespace ParquetFormatExample
{
  internal class Program
  {
    static async Task Main()
    {
      string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "exemple.parquet");

      // 1) Définir le schéma
      var schema = new ParquetSchema(
          new DataField<int>("id"),
          new DataField<string>("nom"),
          new DataField<int>("age")
      );

      // Données
      int[] ids = { 1, 2, 3, 4 };
      string[] noms = { "Alice", "Bob", "Charlie", "Diane" };
      int[] ages = { 28, 35, 42, 31 };

      // 2) Écriture
      using (Stream fs = File.Create(filePath))
      {
        using (var writer = await ParquetWriter.CreateAsync(schema, fs))
        {
          var rg = writer.CreateRowGroup();

          await rg.WriteColumnAsync(new DataColumn((DataField)schema.Fields[0], ids));
          await rg.WriteColumnAsync(new DataColumn((DataField)schema.Fields[1], noms));
          await rg.WriteColumnAsync(new DataColumn((DataField)schema.Fields[2], ages));
        }
      }

      Console.WriteLine("Fichier Parquet écrit !");

      // 3) Lecture
      using (Stream fs = File.OpenRead(filePath))
      {
        using (var reader = await ParquetReader.CreateAsync(fs))
        {
          var readSchema = reader.Schema;

          for (int i = 0; i < reader.RowGroupCount; i++)
          {
            var rg = reader.OpenRowGroupReader(i);

            var idsRead = (int[])(await rg.ReadColumnAsync((DataField)readSchema.Fields[0])).Data;
            var nomsRead = (string[])(await rg.ReadColumnAsync((DataField)readSchema.Fields[1])).Data;
            var agesRead = (int[])(await rg.ReadColumnAsync((DataField)readSchema.Fields[2])).Data;

            for (int row = 0; row < idsRead.Length; row++)
            {
              Console.WriteLine($"{idsRead[row]} | {nomsRead[row]} | {agesRead[row]} ans");
            }
          }
        }
      }

      Console.WriteLine("Lecture terminée.");
      Console.ReadKey();
    }
  }
}

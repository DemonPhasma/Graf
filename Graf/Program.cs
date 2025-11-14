using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MetroRouteFinder
{
    public class Station
    {
        public int Id { get; init; }
        public string Name { get; init; } = "";
        public int LineId { get; init; }
        public string LineName { get; init; } = "";
        public string LineColor { get; init; } = "";
    }

    public class Edge
    {
        public int FromId { get; init; }
        public int ToId { get; init; }
        public int Time { get; init; }
    }

    public class Graph
    {
        public Dictionary<int, Station> Stations { get; } = new Dictionary<int, Station>();
        public Dictionary<int, List<(int toId, int time)>> Adj { get; } = new Dictionary<int, List<(int, int)>>();

        public void AddStation(Station s)
        {
            Stations[s.Id] = s;
            if (!Adj.ContainsKey(s.Id))
            {
                Adj[s.Id] = new List<(int, int)>();
            }
        }

        public void AddUndirectedEdge(int a, int b, int time)
        {
            if (!Adj.ContainsKey(a)) Adj[a] = new List<(int, int)>();
            if (!Adj.ContainsKey(b)) Adj[b] = new List<(int, int)>();
            Adj[a].Add((b, time));
            Adj[b].Add((a, time));
        }
    }

    public static class Dijkstra
    {
        public static (int totalTime, List<int> path) ShortestPath(Graph g, int sourceId, int targetId)
        {
            if (!g.Stations.ContainsKey(sourceId)) throw new ArgumentException("Начальная станция не найдена");
            if (!g.Stations.ContainsKey(targetId)) throw new ArgumentException("Конечная станция не найдена");

            var dist = new Dictionary<int, int>();
            var prev = new Dictionary<int, int?>();
            var visited = new HashSet<int>();

            foreach (var id in g.Stations.Keys)
            {
                dist[id] = int.MaxValue;
                prev[id] = null;
            }
            dist[sourceId] = 0;

            var pq = new PriorityQueue<int, int>();
            pq.Enqueue(sourceId, 0);

            while (pq.Count > 0)
            {
                pq.TryDequeue(out var u, out _);
                if (visited.Contains(u)) continue;
                visited.Add(u);
                if (u == targetId) break;

                if (!g.Adj.TryGetValue(u, out var edges)) continue;
                foreach (var (v, w) in edges)
                {
                    if (visited.Contains(v)) continue;
                    var nd = dist[u] == int.MaxValue ? int.MaxValue : dist[u] + w;
                    if (nd < dist[v])
                    {
                        dist[v] = nd;
                        prev[v] = u;
                        pq.Enqueue(v, nd);
                    }
                }
            }

            if (dist[targetId] == int.MaxValue)
            {
                return (int.MaxValue, new List<int>());
            }

            
            var path = new List<int>();
            int? cur = targetId;
            while (cur is not null)
            {
                path.Add(cur.Value);
                cur = prev[cur.Value];
            }
            path.Reverse();
            return (dist[targetId], path);
        }
    }

    public class Program
    {
       
        private const string EdgesCsv = @"from_id;to_id;time
1;2;2
2;3;3
3;4;2
4;5;3
5;6;2
6;7;2
7;8;2
8;9;2
9;10;2
10;11;2
11;12;2
12;13;2
13;14;2
14;15;2
15;16;3
16;17;3
17;18;3
18;19;3
51;52;3
52;53;2
53;54;3
54;55;2
55;56;3
56;57;2
57;58;2
58;59;3
59;60;2
60;61;2
61;62;2
62;63;2
63;64;2
64;65;3
65;66;2
66;67;3
67;68;2
101;102;3
102;103;2
103;104;3
104;105;2
105;106;3
106;107;4
151;152;3
152;153;2
153;154;3
154;155;2
155;156;3
156;157;2
157;158;3
158;159;2
159;160;2
160;161;3
161;162;2
162;151;3
201;202;2
202;203;2
203;204;3
### ПЕРЕСАДКИ ###
# Сокольническая <-> Кольцевая
6;158;5
13;152;4
# Замоскворецкая <-> Кольцевая
59;161;4
64;155;5
# Сокольническая <-> Замоскворецкая
10;62;3
# Сокольническая <-> Филёвская
11;201;4
# Замоскворецкая <-> Арбатско-Покровская
59;101;5
# Кольцевая <-> Филёвская
151;204;4";

        //станции
        private const string StationsCsv = @"id;name;line_id;line_name;line_color
1;Бульвар Рокоссовского;1;Сокольническая;красная
2;Черкизовская;1;Сокольническая;красная
3;Преображенская площадь;1;Сокольническая;красная
4;Сокольники;1;Сокольническая;красная
5;Красносельская;1;Сокольническая;красная
6;Комсомольская;1;Сокольническая;красная
7;Красные Ворота;1;Сокольническая;красная
8;Чистые пруды;1;Сокольническая;красная
9;Лубянка;1;Сокольническая;красная
10;Охотный Ряд;1;Сокольническая;красная
11;Библиотека им. Ленина;1;Сокольническая;красная
12;Кропоткинская;1;Сокольническая;красная
13;Парк культуры;1;Сокольническая;красная
14;Фрунзенская;1;Сокольническая;красная
15;Спортивная;1;Сокольническая;красная
16;Воробьёвы горы;1;Сокольническая;красная
17;Университет;1;Сокольническая;красная
18;Проспект Вернадского;1;Сокольническая;красная
19;Юго-Западная;1;Сокольническая;красная
51;Ховрино;2;Замоскворецкая;зеленая
52;Беломорская;2;Замоскворецкая;зеленая
53;Речной вокзал;2;Замоскворецкая;зеленая
54;Водный стадион;2;Замоскворецкая;зеленая
55;Войковская;2;Замоскворецкая;зеленая
56;Сокол;2;Замоскворецкая;зеленая
57;Аэропорт;2;Замоскворецкая;зеленая
58;Динамо;2;Замоскворецкая;зеленая
59;Белорусская;2;Замоскворецкая;зеленая
60;Маяковская;2;Замоскворецкая;зеленая
61;Тверская;2;Замоскворецкая;зеленая
62;Театральная;2;Замоскворецкая;зеленая
63;Новокузнецкая;2;Замоскворецкая;зеленая
64;Павелецкая;2;Замоскворецкая;зеленая
65;Автозаводская;2;Замоскворецкая;зеленая
66;Технопарк;2;Замоскворецкая;зеленая
67;Коломенская;2;Замоскворецкая;зеленая
68;Каширская;2;Замоскворецкая;зеленая
101;Парк Победы;3;Арбатско-Покровская;синяя
102;Славянский бульвар;3;Арбатско-Покровская;синяя
103;Кунцевская;3;Арбатско-Покровская;синяя
104;Молодёжная;3;Арбатско-Покровская;синяя
105;Крылатское;3;Арбатско-Покровская;синяя
106;Строгино;3;Арбатско-Покровская;синяя
107;Мякинино;3;Арбатско-Покровская;синяя
151;Киевская;4;Кольцевая;коричневая
152;Парк культуры;4;Кольцевая;коричневая
153;Октябрьская;4;Кольцевая;коричневая
154;Добрынинская;4;Кольцевая;коричневая
155;Павелецкая;4;Кольцевая;коричневая
156;Таганская;4;Кольцевая;коричневая
157;Курская;4;Кольцевая;коричневая
158;Комсомольская;4;Кольцевая;коричневая
159;Проспект Мира;4;Кольцевая;коричневая
160;Новослободская;4;Кольцевая;коричневая
161;Белорусская;4;Кольцевая;коричневая
162;Краснопресненская;4;Кольцевая;коричневая
201;Александровский сад;5;Филёвская;голубая
202;Арбатская;5;Филёвская;голубая
203;Смоленская;5;Филёвская;голубая
204;Киевская;5;Филёвская;голубая";

        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var graph = BuildGraph(StationsCsv, EdgesCsv);

            Console.WriteLine("Введите начальную станцию (id или имя):");
            var fromInput = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine("Введите конечную станцию (id или имя):");
            var toInput = Console.ReadLine()?.Trim() ?? "";

            if (!TryResolveStationId(graph, fromInput, out int fromId))
            {
                Console.WriteLine("Не удалось распознать начальную станцию.");
                return;
            }
            if (!TryResolveStationId(graph, toInput, out int toId))
            {
                Console.WriteLine("Не удалось распознать конечную станцию.");
                return;
            }

            var (totalTime, path) = Dijkstra.ShortestPath(graph, fromId, toId);
            if (path.Count == 0 || totalTime == int.MaxValue)
            {
                Console.WriteLine("Маршрут не найден.");
                return;
            }

            PrintRoute(graph, path, totalTime);
        }

        private static Graph BuildGraph(string stationsCsv, string edgesCsv)
        {
            var graph = new Graph();

            // Станции
            foreach (var raw in stationsCsv.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var line = raw.Trim();
                if (line.Length == 0) continue;
                if (line.StartsWith("#")) continue;
                if (line.StartsWith("id;")) continue;

                var parts = line.Split(';');
                if (parts.Length < 5) continue;

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
                    continue;

                var station = new Station
                {
                    Id = id,
                    Name = parts[1],
                    LineId = int.TryParse(parts[2], out var lid) ? lid : 0,
                    LineName = parts[3],
                    LineColor = parts[4]
                };
                graph.AddStation(station);
            }

            
            foreach (var raw in edgesCsv.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var line = raw.Trim();
                if (line.Length == 0) continue;
                if (line.StartsWith("#")) continue;
                if (line.StartsWith("###")) continue;
                if (line.StartsWith("from_id;")) continue;

                var parts = line.Split(';');
                if (parts.Length < 3) continue;

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int a)) continue;
                if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int b)) continue;
                if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int t)) continue;

                // Добавляем только если обе станции известны
                if (!graph.Stations.ContainsKey(a) || !graph.Stations.ContainsKey(b)) continue;

                graph.AddUndirectedEdge(a, b, t);
            }

            return graph;
        }

        private static bool TryResolveStationId(Graph g, string input, out int stationId)
        {
            stationId = 0;
            if (int.TryParse(input, out int id) && g.Stations.ContainsKey(id))
            {
                stationId = id;
                return true;
            }

            //поиск по имени
            var match = g.Stations.Values
                .FirstOrDefault(s => string.Equals(s.Name, input, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
            {
                stationId = match.Id;
                return true;
            }

            //частичное совпадение
            match = g.Stations.Values
                .FirstOrDefault(s => s.Name.StartsWith(input, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
            {
                stationId = match.Id;
                return true;
            }

            return false;
        }

        private static void PrintRoute(Graph g, List<int> path, int totalTime)
        {
            Console.WriteLine($"Время в пути: {totalTime} мин.");
            Console.WriteLine("Маршрут:");

            string? prevLine = null;
            for (int i = 0; i < path.Count; i++)
            {
                var st = g.Stations[path[i]];
                bool isTransfer = false;

                if (i > 0)
                {
                    var prev = g.Stations[path[i - 1]];
                    isTransfer = prev.LineId != st.LineId;
                }

                var marker = isTransfer ? " (пересадка)" : "";
                Console.WriteLine($" - {st.Name} [{st.LineName}] {marker}");

                prevLine = st.LineName;
            }
        }
    }
}
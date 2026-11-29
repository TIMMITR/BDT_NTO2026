using System.Collections.Generic;
using Configs;
using Features.CalcPack;
using Features.GridPack;
using Features.GridPack.Components;
using Features.GridPack.Data;
using Scellecs.Morpeh;

namespace Features.FightPack.ShapeStrategy
{
    public class ConeStrategy : IShapeStrategy
    {
        public bool TryAim(GridComponent gridComp, Stash<CellTileComponent> tiles, SpellConfigSo spell, CellCoord from, CellCoord to, out CellCoord dir)
        {
            dir = default;
 
            if (!GridData.Contains(gridComp, to))
                return false;
 
            if (from.DistanceTo(to) > spell.range)
                return false;
 
            dir = from.DirectionTo(to);
            return dir != default;
        }

        public void CollectCells(GridComponent gridComp, Stash<CellTileComponent> tiles, SpellConfigSo spell, CellCoord from, CellCoord to, CellCoord dir,
            List<CellCoord> result)
        {
            foreach (var cell in ConeCells(from, dir, spell.range))
                if (GridData.Contains(gridComp, cell))
                    result.Add(cell);
        }

        public void CollectRangeCells(GridComponent gridComp, Stash<CellTileComponent> tiles, SpellConfigSo spell,
            CellCoord from, CellCoord to, CellCoord dir, List<CellCoord> result) { }

        public CellCoord GetStartPoint(CellCoord from, CellCoord to) => from;
        
        private static IEnumerable<CellCoord> ConeCells(CellCoord from, CellCoord dir, int range)
        {
            var i = HexMath.Directions.IndexOf(dir);
            if (i < 0)
                yield break;
 
            var left = HexMath.Directions[(i + 5) % 6];
            var right = HexMath.Directions[(i + 1) % 6];
 
            for (var r = 1; r <= range; r++)
            {
                for (var a = 0; a <= r; a++)
                    yield return from + left * a + right * r;
                for (var b = 0; b < r; b++)
                    yield return from + left * r + right * b;
            }
        }
    }
}

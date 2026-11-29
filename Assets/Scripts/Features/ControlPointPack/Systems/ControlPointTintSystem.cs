using Configs;
using Features.ControlPointPack.Components;
using Features.MeshPack.Components;
using Scellecs.Morpeh;

namespace Features.ControlPointPack.Systems
{
    public class ControlPointTintSystem : ISystem
    {
        public World World { get; set; }

        private readonly WorldSettingsSo _worldSettings;

        private Filter _controlPointFilter;

        private Stash<ControlPointComponent> _controlPointStash;
        private Stash<UnitMaterialsComponent> _unitMaterialsStash;

        public ControlPointTintSystem(WorldSettingsSo worldSettings)
        {
            _worldSettings = worldSettings;
        }

        public void OnAwake()
        {
            _controlPointFilter = World.Filter.With<ControlPointComponent>().Build();

            _controlPointStash = World.GetStash<ControlPointComponent>();
            _unitMaterialsStash = World.GetStash<UnitMaterialsComponent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var point in _controlPointFilter)
            {
                if (!_unitMaterialsStash.Has(point))
                    continue;

                var color = _controlPointStash.Get(point).teamSide switch
                {
                    TeamSide.Player => _worldSettings.controlPointPlayerColor,
                    TeamSide.Enemy => _worldSettings.controlPointEnemyColor,
                    _ => _worldSettings.controlPointFreeColor
                };

                _unitMaterialsStash.Get(point).view.SetColor(color);
            }
        }

        public void Dispose() { }
    }
}

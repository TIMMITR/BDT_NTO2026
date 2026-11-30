using Features.ScenePack;
using Features.StoryPack.Requests;
using Plugins.EasyTransitions.Scripts;
using PrimeTween;
using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.UI;

namespace Features.StoryPack.Views
{
    public class StoryView : MonoBehaviour
    {
        [SerializeField] private Image[] panels;
        [SerializeField] private float panelShowDuration = 0.35f;
        [SerializeField] private float panelDelay = 0.8f;
        [SerializeField] private float endDelay = 0.6f;
        [SerializeField] private TransitionSettings transition;

        private Request<StoryPlayRequest> _playRequest;
        private Request<SceneRequest> _sceneRequest;
        private float[] _panelAlphas;
        private string _sceneName;
        private bool _playing;

        private void Start()
        {
            _panelAlphas = new float[panels.Length];

            for (var i = 0; i < panels.Length; i++)
            {
                if (panels[i] == null) continue;
                _panelAlphas[i] = panels[i].color.a;
                panels[i].gameObject.SetActive(false);
            }

            if (World.Default == null) return;

            _playRequest = World.Default.GetRequest<StoryPlayRequest>();
            _sceneRequest = World.Default.GetRequest<SceneRequest>();
        }

        private void LateUpdate()
        {
            if (_playRequest == null || _playing) return;

            foreach (var request in _playRequest.Consume())
            {
                _sceneName = request.sceneName;
                Play();
            }
        }

        private void Play()
        {
            _playing = true;

            var sequence = Sequence.Create();
            for (var i = 0; i < panels.Length; i++)
            {
                var panel = panels[i];
                if (panel == null) continue;

                var alpha = _panelAlphas[i];
                sequence.ChainCallback(this, _ => ShowPanel(panel, alpha));
                sequence.ChainDelay(panelDelay);
            }

            sequence.ChainDelay(endDelay);
            sequence.ChainCallback(this, view => view.Finish());
        }

        private void ShowPanel(Image panel, float alpha)
        {
            var color = panel.color;
            color.a = 0f;
            panel.color = color;
            panel.gameObject.SetActive(true);
            Tween.Alpha(panel, alpha, panelShowDuration, Ease.OutQuad);
        }

        private void Finish()
        {
            _playing = false;
            _sceneRequest.Publish(new SceneRequest
            {
                sceneName = _sceneName,
                transition = transition
            }, allowNextFrame:true);
        }
    }
}

using CTNOriginals.PlatformReplayer.Attributes.Composite;
using CTNOriginals.PlatformReplayer.Utilities;
using Sirenix.OdinInspector;
using UnityEngine;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class AudioManager : Singleton<AudioManager> {
		public class CLevelMusic {
			public AudioClip Normal;
			public AudioClip Reversed;
		}

		public CLevelMusic Music;

		[ConfigGroup, InlineProperty, SerializeField]
		private MinMax<float> pitchCap;
		[ConfigGroup, Range(0, 3), SerializeField]
		private float basePitch = 1;

		AudioSource _audioSource => ReferenceManager.Instance.AudioSource;
		ReferenceManager.EGameState _gameState => ReferenceManager.Instance.GameState;

		private void Start() {
			this.Music = new CLevelMusic {
				Normal = ReferenceManager.Instance.MusicClip,
				Reversed = ReferenceManager.Instance.MusicClipReverse
			};
		}

		private void Update() {
			if (_gameState != ReferenceManager.EGameState.Rewinding) {
				this.SetPitch(this.basePitch);
				return;
			}

			this.SetPitch(Mathf.Lerp(1, this.pitchCap.Max, RewindManager.Instance.ProgressCurve));
		}

		private void SetPitch(float value) {
			_audioSource.pitch = Mathf.Clamp(value, this.pitchCap.Min, this.pitchCap.Max);
		}

		public void SwapMusicClips() {
			AudioClip currentClip = (_audioSource.clip == this.Music.Normal) ? this.Music.Normal : this.Music.Reversed;
			AudioClip targetClip = (currentClip == this.Music.Normal) ? this.Music.Reversed : this.Music.Normal;

			int targetProgress = currentClip.samples - _audioSource.timeSamples;
			
			if (targetProgress < 0) {
				targetProgress = currentClip.samples + targetProgress;
			} else if (targetProgress > currentClip.samples) {
				targetProgress -= currentClip.samples;
			}

			_audioSource.clip = targetClip;

			if (targetClip != this.Music.Normal) {
				_audioSource.timeSamples = targetProgress;
			} else {
				_audioSource.timeSamples = 0;
			}

			_audioSource.Play();
		}
	}
}

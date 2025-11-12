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

		// [ConfigGroup, InlineProperty, SerializeField]
		// [Tooltip("The time factor will be halved and the curve will be evaluated twice, one for down, the next for reverse up into negative pitch.")]
		// private SCurveTime audioReverseCurve;
		// [ConfigGroup, Range(0, 0.5f), SerializeField]
		// [Tooltip("This will dictate how detauled the audio reverse is.\nif this value is 0.1f and the time factor of the curve 1.0f, the pitch will be adjusted 10 times.\nIn other words, this value is how many seconds each step takes.")]
		// private float audioReverseTimeStep;
		// [ConfigGroup, Range(0, -3), SerializeField]
		// private float audioMaxReversePitch;

		[ConfigGroup, Range(0, 2), SerializeField]
		private float timeScalePitchMult = 1;

		AudioSource audioSource => ReferenceManager.Instance.AudioSource;
		ReferenceManager.EGameState gameState => ReferenceManager.Instance.GameState;

		private void Start() {
			this.Music = new CLevelMusic {
				Normal = ReferenceManager.Instance.MusicClip,
				Reversed = ReferenceManager.Instance.MusicClipReverse
			};

			Debug.Log($"{this.Music.Normal.samples} - {this.Music.Reversed.samples} = {this.Music.Normal.samples - this.Music.Reversed.samples}");

			// this.audioMaxReversePitch = (ReferenceManager.Instance.IsWebBuild) ? Mathf.Abs(this.audioMaxReversePitch) : this.audioMaxReversePitch;
		}

		private void Update() {
			if (gameState != ReferenceManager.EGameState.Rewinding) {
				audioSource.pitch = 1;
				return;
			}

			audioSource.pitch = Mathf.Clamp(RewindManager.Instance.TimeScale * this.timeScalePitchMult, 1, 2.5f);
		}

		public void ReverseMusic() {
			AudioClip currentClip = audioSource.clip;
			AudioClip targetClip = (currentClip == this.Music.Normal) ? this.Music.Reversed : this.Music.Normal;
			int dir = (currentClip == this.Music.Normal) ? 1 : -1;

			// int sampleProg = audioSource.timeSamples;
			// int maxSamples = currentClip.samples;
			// float progress = (float)sampleProg / maxSamples;
			int targetProgress = currentClip.samples - audioSource.timeSamples;
			
			if (targetProgress < 0) {
				targetProgress = currentClip.samples + targetProgress;
			} else if (targetProgress > currentClip.samples) {
				targetProgress -= currentClip.samples;
			}

			audioSource.clip = targetClip;
			if (targetClip != this.Music.Normal) {
				audioSource.timeSamples = targetProgress;
			} else {
				audioSource.timeSamples = 0;
			}
			audioSource.Play();
		}
	}
}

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

		[ConfigGroup, Range(0, 0.5f), SerializeField]
		//? The percentage of prograss it will take to transition from pitch value 1 to 0.
		//- If this value is 0.2f, the fadeout will be between 0 and 0.2 of the rewind progress and the fadeout will happen at 0.8 and 1.
		private float transitionSegment;


		[FoldoutGroup("Debug"), Range(0, 1), SerializeField]
		private float D_progress;
		[FoldoutGroup("Debug"), PropertyRange(0, "@Mathf.Max(1, transitionProg)"), ReadOnly, SerializeField]
		private float transitionProg;
		[FoldoutGroup("Debug"), PropertyRange("@pitchCap.Min", "@pitchCap.Max"), ReadOnly, SerializeField]
		private float pitch;

		// [SerializeField]
		// private bool isTransitioning = false;
		// [SerializeField]
		// private bool hasSwaped = false;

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
				// if (this.isTransitioning || _audioSource.pitch != this.basePitch || _audioSource.clip != this.Music.Normal) {
				// 	this.isTransitioning = false;
				// 	this.hasSwaped = false;
				// 	this.pitch = this.basePitch;

				// 	this.SetPitch(this.basePitch);
				// 	_audioSource.clip = this.Music.Normal;
				// }
				
				this.SetPitch(this.basePitch);
				return;
			}

			// float rewindProg = RewindManager.Instance.Progress;

			// if (rewindProg < transitionSegment || 1 - rewindProg < transitionSegment) {
			// 	if (!this.isTransitioning) {
			// 		this.isTransitioning = true;
			// 		this.hasSwaped = false;
			// 		this.pitch = this.basePitch;
			// 	}

			// 	// this.DoTransition(rewindProg);
			// 	return;
			// }

			// if (this.isTransitioning) {
			// 	this.isTransitioning = false;
			// 	this.hasSwaped = false;
			// }

			//? the value that would be added to the base pitch
			//! Temp solution
			//TODO Should just impliment an audiomixer and reduce the pitch up effect
			// float pitchAddition = RewindManager.Instance.TimeScale - this.basePitch;
			// _audioSource.pitch = this.basePitch + (pitchAddition * this.pitchMult);
			this.SetPitch(Mathf.Lerp(1, this.pitchCap.Max, RewindManager.Instance.ProgressCurve));
		}

		private void SetPitch(float value) {
			_audioSource.pitch = Mathf.Clamp(value, this.pitchCap.Min, this.pitchCap.Max);
		}

		// private void CalculateState(float prog) {
		// 	this.transitionProg = ((prog < this.transitionSegment) ? prog : 1 - prog) / this.transitionSegment;
		// 	float pitchProg = Mathf.Abs(1 - (this.transitionProg * 2));
			
		// 	if (this.hasSwaped && prog < 0.5f) {
		// 		float endPitch = RewindManager.Instance.GetTimeScaleAtProgress(this.transitionSegment);
		// 		this.pitch = Mathf.Lerp(0, endPitch, pitchProg);
		// 	} else {
		// 		this.pitch = pitchProg;
		// 	}

		// 	this.SetPitch(this.pitch);
		// }

		// private void DoTransition(float prog) {
		// 	this.CalculateState(prog);
			
		// 	if (!this.hasSwaped && this.transitionProg >= 0.5f) {
		// 		this.SwapMusicClips();
		// 		this.hasSwaped = true;
		// 	}
		// }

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

		// private void OnValidate() {
		// 	if (Application.isPlaying) {
		// 		return;
		// 	}

		// 	this.CalculateState(this.D_progress);
		// }
	}
}

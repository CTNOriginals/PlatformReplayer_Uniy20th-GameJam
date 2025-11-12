using System.Collections;
using System.Collections.Generic;
using CTNOriginals.PlatformReplayer.Attributes.Composite;
using CTNOriginals.PlatformReplayer.Player;
using CTNOriginals.PlatformReplayer.Utilities;
using Sirenix.OdinInspector;
using UnityEngine;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class RecorderManager : Singleton<RecorderManager> {
		[System.Serializable]
		public class CPlayerRecording {
			public Color Color;
			public List<Vector2> Positions = new List<Vector2>();
		}

		public enum EState {
			Recording,
			Replaying,
		}

		[ConfigGroup, SerializeField]
		private List<Color> replayColors;

		[Space]

		[RuntimeGroup]
		public List<CPlayerRecording> Recordings = new List<CPlayerRecording>();
		public CPlayerRecording Current => this.Recordings[this.Recordings.Count - 1];
		[RuntimeGroup]
		public List<Replayer> Replayers;

		[RuntimeGroup]
		public EState State;

		PlayerController player => ReferenceManager.Instance.PlayerController;
		ReferenceManager.EGameState gameState => ReferenceManager.Instance.GameState;
		AudioSource audioSource => ReferenceManager.Instance.AudioSource;

		private void Start() {
			this.NewRecording();
			ReferenceManager.Instance.GameState = ReferenceManager.EGameState.Playing;
		}

		//? This needs to be FixedUpdate to ensure that
		//? every part of a recording is timed exactly on the same frame with every other recording
		private void FixedUpdate() {
			if (this.gameState != ReferenceManager.EGameState.Playing) {
				return;
			}

			this.Current.Positions.Add(this.player.transform.position);
		}

		private void NewRecording() {
			CPlayerRecording rec = new CPlayerRecording() {
				Color = this.replayColors[this.Recordings.Count % replayColors.Count]
			};

			this.Recordings.Add(rec);
		}

		public Replayer CreateReplayer() {
			//?? Use object pool instead maybe?
			GameObject newReplayer = Instantiate(
				original: ReferenceManager.Instance.PlayerRecordingPrefab,
				position: this.Current.Positions[this.Current.Positions.Count - 1],
				rotation: ReferenceManager.Instance.PlayerRecordingPrefab.transform.rotation,
				parent: ReferenceManager.Instance.ReplayerHolder
			);

			Replayer replayer = newReplayer.GetComponent<Replayer>();

			replayer.Recording = this.Current;
			replayer.Initialize();
			this.Replayers.Add(replayer);

			return replayer;
		}

		public void Replay() {
			Vector2 startPos = ReferenceManager.Instance.PlayerStartPosition;
			this.player.transform.position = new Vector2(
				startPos.x
				+ (this.player.transform.localScale.x * 2)
				* (int)(this.Recordings.Count / this.replayColors.Count),
				startPos.y
				+ (this.player.transform.localScale.y * 2)
				* (this.Recordings.Count - ((int)(this.Recordings.Count / this.replayColors.Count) * this.replayColors.Count))
			);

			foreach (Replayer rep in this.Replayers) {
				rep.StartReplayer();
			}

			this.NewRecording();

			TimeManager.Instance.ResetTimer();
			ReferenceManager.Instance.GameState = ReferenceManager.EGameState.Playing;
		}
		
		public void SetAllReplayerPositionsByIndex(int index) {
			foreach (Replayer replayer in this.Replayers) {
				if (index >= replayer.Recording.Positions.Count) {
					continue;
				}
				
				replayer.transform.position = replayer.Recording.Positions[index];
			}
		}
	}
	
}

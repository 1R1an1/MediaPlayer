/* SPDX-License-Identifier: MPL-2.0
 * Copyright (c) 2026 1R1an1 */
using System.Text.Json.Serialization;

namespace MediaPlayer.Models;

public class LastState
{
    [JsonInclude]
    [JsonPropertyName("Playlist")]
    private PlaylistPublicState _playlist;

    [JsonIgnore]
    public PlaylistState Playlist
    {
        get => new PlaylistState
        {
            Created = _playlist.Created,
            CurrentIndex = _playlist.CurrentIndex,
            ItemsOrder = _playlist.ItemsOrder,
            OriginalPaths = _playlist.OriginalPaths,
            LoopMode = _playlist.LoopMode,
            Shuffle = _playlist.Shuffle,
            PlaylistPath = _playlist.PlaylistPath
        };

        set
        {
            _playlist.Created = value.Created;
            _playlist.CurrentIndex = value.CurrentIndex;
            _playlist.ItemsOrder = value.ItemsOrder;
            _playlist.OriginalPaths = value.OriginalPaths;
            _playlist.LoopMode = value.LoopMode;
            _playlist.Shuffle = value.Shuffle;
            _playlist.PlaylistPath = value.PlaylistPath;
        }
    }

    [JsonInclude]
    [JsonPropertyName("Player")]
    private PlayerPublicState _player;

    [JsonIgnore]
    public PlayerState Player
    {
        get => new PlayerState { Created = _player.Created, PositionSec = _playlist.PositionSec, Volume = _player.Volume, AutomaticReproduction = _player.AutomaticReproduction };
        set
        {
            _player.Created = value.Created;
            _player.Volume = value.Volume;
            _player.AutomaticReproduction = value.AutomaticReproduction;
            _playlist.PositionSec = value.PositionSec;
        }
    }

    [JsonConstructor]
    public LastState(PlaylistPublicState _playlist, PlayerPublicState _player)
    {
        this._playlist = _playlist ?? new() { Created = false };
        this._player = _player ?? new() { Created = false };
    }

    public LastState()
    {
        _player = new() { Created = false };
        _playlist = new() { Created = false };
    }
}

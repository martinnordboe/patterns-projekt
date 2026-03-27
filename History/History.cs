using System;
using System.Collections.Generic;

namespace TestBrush.History
{
	public interface IDrawingCommand
	{
		void Execute();
		void Undo();
	}

	// Command pattern
	// Gemmer snapshots af pixelbufferen FØR og EFTER,
	// så handlingen kan fortrydes (Undo) eller genoprettes (Redo)
	// Begge snapshots sendes ind i konstruktøren
	public class BitmapSnapshotCommand : IDrawingCommand
	{
		byte[] _liveBuffer;
		byte[] _snapshotBefore;
		byte[] _snapshotAfter;

		public BitmapSnapshotCommand(byte[] snapshotBefore, byte[] liveBuffer)
		{
			_liveBuffer = liveBuffer;
			_snapshotBefore = new byte[snapshotBefore.Length];
			Array.Copy(snapshotBefore, _snapshotBefore, snapshotBefore.Length);
			_snapshotAfter = new byte[liveBuffer.Length];
			Array.Copy(liveBuffer, _snapshotAfter, liveBuffer.Length);
		}

		// Gendanner tilstanden efter handlingen
		public void Execute()
		{
			Array.Copy(_snapshotAfter, _liveBuffer, _liveBuffer.Length);
		}

		// Gendanner tilstanden før handlingen
		public void Undo()
		{
			Array.Copy(_snapshotBefore, _liveBuffer, _liveBuffer.Length);
		}
	}

	// Command pattern historik
	// Holder to lister:
	// _undoList - handlinger der kan fortrydes, med nyeste sidst
	// _redoList - handlinger der kan genoprettes også med nyeste sidst
	// Maksimalt 10 trin gemmes for at begrænse hukommelsesforbruget.
	public class DrawingHistory
	{
		int _maxHistory = 10;
		List<IDrawingCommand> _undoList = new List<IDrawingCommand>();
		List<IDrawingCommand> _redoList = new List<IDrawingCommand>();

		public bool CanUndo => _undoList.Count > 0;
		public bool CanRedo => _redoList.Count > 0;

		public void AddCommand(IDrawingCommand command)
		{
			_redoList.Clear();
			_undoList.Add(command);

			if (_undoList.Count > _maxHistory)
			{
				_undoList.RemoveAt(0);
			}
		}

		public void Undo()
		{
			if (!CanUndo)
			{
				return;
			}
			IDrawingCommand command = _undoList[_undoList.Count - 1];
			_undoList.RemoveAt(_undoList.Count - 1);
			command.Undo();
			_redoList.Add(command);
		}

		public void Redo()
		{
			if (!CanRedo)
			{
				return;
			}
			IDrawingCommand command = _redoList[_redoList.Count - 1];
			_redoList.RemoveAt(_redoList.Count - 1);
			command.Execute();
			_undoList.Add(command);
		}

		public void Clear()
		{
			_undoList.Clear();
			_redoList.Clear();
		}
	}
}
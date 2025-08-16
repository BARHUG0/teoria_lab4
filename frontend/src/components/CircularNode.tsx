import { Handle, Position } from "@xyflow/react";

function CircularNode(props) {
  return (
    <div className="rounded-full bg-white border-blue-800 border w-16 h-16 flex justify-center items-center">
      <p>{props.data.label}</p>
      <Handle type="source" position={Position.Bottom} />

      <Handle type="target" position={Position.Top} />
    </div>
  );
}

export const nodeTypes = {
  circularNode: CircularNode,
};

export default CircularNode;
